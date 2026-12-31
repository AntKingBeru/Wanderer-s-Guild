// A clickable guild object (desk, quest board, lounge…): its name, the screen it opens, its colliders, and its hover
// outline. Registered in GuildInteractables while enabled.
using UnityEngine;

namespace WanderersGuild
{
    [DisallowMultipleComponent]
    public class GuildInteractable : MonoBehaviour, IWorldInteractable
    {
        [Tooltip("Shown in the label above the object while hovered.")]
        [SerializeField] private string displayName = "Reception Desk";

        [Tooltip("The screen a click opens (also how attention marks find this object).")]
        [SerializeField] private MenuPanelId opens = MenuPanelId.ReceptionDesk;

        [Tooltip("Extra height above the object's top for the label anchor (units).")]
        [SerializeField] private float labelHeight = 0.1f;

        private Renderer[] _renderers;
        private uint[] _originalLayers;
        private bool _isHovered;
        private bool _isOutlined;

        public string DisplayName => displayName;
        // True while the pointer is over it (its name label is showing) — attention marks step aside then.
        public bool IsHovered => _isHovered;
        
        // The hover label's text: the name plus a live count where one helps (InteractableLabels).
        // NOTE: Explicit — the hover label reads it through IWorldInteractable, while code holding a GuildInteractable still
        // gets the plain DisplayName.
        string IWorldInteractable.DisplayName => InteractableLabels.HoverText(displayName, opens);
        
        public MenuPanelId Opens => opens;

        // World point the name label sits above: the top-center of the combined renderer bounds.
        public Vector3 LabelAnchor
        {
            get
            {
                var bounds = CombinedBounds();
                return new Vector3(bounds.center.x, bounds.max.y + labelHeight, bounds.center.z);
            }
        }

        // NOTE: Colliders go on the Interactable layer; a model without one gets a box fitted to its renderers
        // (approximate for rotated children — add your own collider where it matters).
        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _originalLayers = new uint[_renderers.Length];
            for (var i = 0; i < _renderers.Length; i++)
                _originalLayers[i] = _renderers[i].renderingLayerMask;

            var colliders = GetComponentsInChildren<Collider>(true);
            if (colliders.Length == 0)
                colliders = new[] { AddFittedBox() };

            var layer = GameConfig.Instance.Interaction.InteractableLayer;
            foreach (var target in colliders)
                target.gameObject.layer = layer;
        }

        private void OnEnable() => GuildInteractables.Register(this);

        // NOTE: Never leave a model outlined, or the outline passes running, after it's disabled or destroyed.
        private void OnDisable()
        {
            GuildInteractables.Unregister(this);
            _isHovered = false;
            RefreshOutline();
        }

        // Hover outline (GuildInteractionController).
        public void SetHighlighted(bool highlighted)
        {
            _isHovered = highlighted;
            RefreshOutline();
        }

        public void Interact(GamePanelHost panels)
        {
            if (panels)
                panels.Open(opens);
        }

        // NOTE: The outline bit and the outline-pass count change only when hover flips.
        private void RefreshOutline()
        {
            var outlined = _isHovered;
            if (outlined == _isOutlined || _renderers == null)
                return;
            _isOutlined = outlined;

            var bit = GameConfig.Instance.Interaction.OutlineBit;
            for (var i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i])
                    _renderers[i].renderingLayerMask = outlined ? _originalLayers[i] | bit : _originalLayers[i];
            }

            if (outlined)
                PixelOutlineRequests.Add();
            else
                PixelOutlineRequests.Remove();
        }

        private Bounds CombinedBounds()
        {
            Bounds bounds = new(transform.position, Vector3.zero);
            if (_renderers == null)
                return bounds;

            var first = true;
            foreach (var target in _renderers)
            {
                if (!target)
                    continue;
                if (first)
                {
                    bounds = target.bounds;
                    first = false;
                }
                else
                    bounds.Encapsulate(target.bounds);
            }
            return bounds;
        }

        private Collider AddFittedBox()
        {
            var bounds = CombinedBounds();
            var box = gameObject.AddComponent<BoxCollider>();
            var scale = transform.lossyScale;

            box.center = transform.InverseTransformPoint(bounds.center);
            box.size = new Vector3(bounds.size.x / Mathf.Max(0.0001f, Mathf.Abs(scale.x)),
                                   bounds.size.y / Mathf.Max(0.0001f, Mathf.Abs(scale.y)),
                                   bounds.size.z / Mathf.Max(0.0001f, Mathf.Abs(scale.z)));
            return box;
        }
    }
}