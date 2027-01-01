// Build mode's marker for the guild door's kept-clear lane: one tinted quad over every cell walls and items must keep off.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Shown only while build mode is open and the guild door exists; redrawn when the rooms change. Uses the build
    // tools' ghost material (none assigned = nothing shown), tinted with a property block (no material copies).
    public class GuildDoorLaneOverlay : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int[] Triangles = { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }; // NOTE: Both faces.

        [SerializeField] private BuildWorldPresenter presenter;
        [Tooltip("Height above the floor (keeps it off the floor tiles).")]
        [SerializeField, Min(0f)] private float lift = 0.02f;

        private readonly Vector3[] _corners = new Vector3[4];
        private MaterialPropertyBlock _block;
        private Transform _holder;
        private MeshRenderer _renderer;
        private Mesh _mesh;
        private bool _buildMode;

        private void Awake()
        {
            var holder = new GameObject("Guild Door Lane");
            _holder = holder.transform;
            _holder.SetParent(transform, false);

            _mesh = new Mesh { name = "Guild Door Lane" };
            holder.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _renderer = holder.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = GameConfig.Instance.BuildTools.GhostMaterial;
            _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.enabled = false;
            _block = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            GameEventsRelay.OnBuildModeChanged.AddListener(OnBuildModeChanged);
            GameEventsRelay.OnRoomsChanged.AddListener(OnRoomsChanged);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnBuildModeChanged.RemoveListener(OnBuildModeChanged);
            GameEventsRelay.OnRoomsChanged.RemoveListener(OnRoomsChanged);
        }

        private void OnDestroy()
        {
            if (_mesh)
                Destroy(_mesh);
        }

        private void OnBuildModeChanged(bool open)
        {
            _buildMode = open;
            Refresh();
        }

        private void OnRoomsChanged(RoomMap _) => Refresh();

        private void Refresh()
        {
            if (!_buildMode || !presenter || presenter.View == null || !_renderer.sharedMaterial || !BuildManager.HasInstance ||
                !GuildDoorLanes.TryFind(BuildManager.Instance.Layout, BuildManager.Instance.Rooms, out var lane))
            {
                _renderer.enabled = false;
                return;
            }

            Draw(lane.Cells, presenter.View.Space);
            _block.Clear();
            var color = GameConfig.Instance.BuildTools.DoorLaneColor;
            _block.SetColor(BaseColorId, color);
            _block.SetColor(ColorId, color);
            _renderer.SetPropertyBlock(_block);
            _renderer.enabled = true;
        }

        // NOTE: Corners go through BuildWorldSpace (the grid's own axes), then into the holder's space.
        private void Draw(RectInt cells, BuildWorldSpace space)
        {
            var up = Vector3.up * (GameConfig.Instance.BuildTools.FloorHeight + lift);
            _corners[0] = _holder.InverseTransformPoint(space.CellPoint(new Vector2(cells.xMin, cells.yMin)) + up);
            _corners[1] = _holder.InverseTransformPoint(space.CellPoint(new Vector2(cells.xMin, cells.yMax)) + up);
            _corners[2] = _holder.InverseTransformPoint(space.CellPoint(new Vector2(cells.xMax, cells.yMax)) + up);
            _corners[3] = _holder.InverseTransformPoint(space.CellPoint(new Vector2(cells.xMax, cells.yMin)) + up);

            _mesh.Clear();
            _mesh.vertices = _corners;
            _mesh.triangles = Triangles;
            _mesh.RecalculateBounds();
        }
    }
}