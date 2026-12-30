// Hover + click for anything interactable in the world (guild objects, adventurers — by ray): outline + name label;
// click → Interact.
using UnityEngine;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    // NOTE: Runs after the camera rig (LateUpdate, order 100), so rays and the label use this frame's final camera pose.
    [DefaultExecutionOrder(100)]
    public class GuildInteractionController : MonoBehaviour
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private WorldViewPresenter view;
        [SerializeField] private GamePanelHost panels;

        private InputAction _point;
        private InputAction _click;
        private WorldHoverLabel _label;
        private IWorldInteractable _hovered;

        // NOTE: Also off in build mode — clicks there build and pick items up, not open screens.
        private bool IsBlocked =>
            (panels && (panels.HasOpenPanel || panels.IsBusy)) ||
            (SceneLoader.HasInstance && SceneLoader.Instance.IsBusy) ||
            (BuildToolController.HasInstance && BuildToolController.Instance.IsActive);

        private void OnEnable()
        {
            var bindings = GameConfig.Instance.InputBindings;
            _point = Enable(bindings.Point);
            _click = Enable(bindings.WorldClick);
        }

        private void Start()
        {
            _label = view ? WorldHoverLabel.Bind(view.DocumentRoot) : null;
            if (_label == null)
                Debug.LogError("[GuildInteractionController] Missing the world label in WorldView.uxml.", this);
        }

        private void OnDisable() => SetHovered(null);

        // NOTE: A hovered target can be destroyed (an adventurer leaving, an item moved) — dropped before it's touched.
        private void LateUpdate()
        {
            if (!IsAlive(_hovered))
                _hovered = null;

            var target = IsBlocked ? null : FindUnderPointer();
            SetHovered(target);

            if (_hovered != null && _click != null && _click.WasPressedThisFrame())
            {
                var clicked = _hovered;
                SetHovered(null);
                clicked.Interact(panels);
                return;
            }

            UpdateLabel();
        }

        // NOTE: Nothing under UI (any pickable element — the HUD bar, the cards) or outside the view (letterbox). While the
        // tutorial gates the world, only its target answers — tested on its own colliders, so an adventurer standing in front
        // can't take the click. (Station and furniture screens come with the UI overhaul.)
        private IWorldInteractable FindUnderPointer()
        {
            if (_point == null || !view || !worldCamera)
                return null;

            var screen = _point.ReadValue<Vector2>();
            if (view.IsPointerOverUI(screen) || !view.TryScreenToView(screen, out var pixel))
                return null;

            var size = view.RenderSize;
            var ray = worldCamera.ViewportPointToRay(new Vector3(pixel.x / size.x, 1f - pixel.y / size.y, 0f));
            var settings = GameConfig.Instance.Interaction;

            if (TutorialGate.IsActive)
            {
                var allowed = TutorialGate.WorldTarget;
                return allowed && allowed.IsHitBy(ray, settings.MaxRayDistance) ? allowed : null;
            }

            if (Physics.Raycast(ray, out var hit, settings.MaxRayDistance, settings.InteractableMask, QueryTriggerInteraction.Collide))
            {
                var hitTarget = hit.collider.GetComponentInParent<IWorldInteractable>();
                if (hitTarget != null)
                    return hitTarget;
            }
            return null;
        }

        private void SetHovered(IWorldInteractable target)
        {
            if (ReferenceEquals(target, _hovered))
                return;

            if (IsAlive(_hovered))
                _hovered.SetHighlighted(false);
            _hovered = target;
            _hovered?.SetHighlighted(true);

            if (_hovered == null)
                _label?.Hide();
        }

        // NOTE: Hidden when the anchor is behind the camera; otherwise centred above it with a small gap.
        private void UpdateLabel()
        {
            if (_hovered == null || _label == null)
                return;

            var viewport = worldCamera.WorldToViewportPoint(_hovered.LabelAnchor);
            if (viewport.z <= 0f)
            {
                _label.Hide();
                return;
            }

            var size = view.RenderSize;
            Vector2 pixel = new(viewport.x * size.x, (1f - viewport.y) * size.y - GameConfig.Instance.Interaction.LabelGap * view.PixelScale);
            _label.Show(_hovered.DisplayName, view.ViewToLocal(pixel));
        }

        // NOTE: Interface references bypass Unity's destroyed-object null — Unity objects check through it.
        private static bool IsAlive(IWorldInteractable target) => target switch
        {
            null => false,
            Object unityObject => unityObject,
            _ => true
        };

        private static InputAction Enable(InputActionReference reference)
        {
            var action = reference ? reference.action : null;
            action?.Enable();
            return action;
        }
    }
}