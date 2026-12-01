// Requests Studio (Tools › Wanderer's Guild › Studio): browse, search, create, edit and delete requests on a preview card you
// type on directly; Save writes the RequestData asset and rebuilds RequestDatabase.
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class RequestStudioWindow : EditorWindow
    {
        // NOTE: Serialized so the request being edited (and its saved state) and the zoom settings survive script reloads.
        [SerializeField] private RequestDraft draft;
        [SerializeField] private RequestDraft saved;
        [SerializeField] private bool hasDraft;
        [SerializeField] private bool fitZoom = true;
        [SerializeField] private int zoom = RequestStudioConfig.DefaultZoom;

        private readonly RequestRepository _repository = new();
        private readonly PartySizeRules _partyRules = new();
        private RequestListPane _list;
        private RequestCardView _card;
        private RequestMetaPane _meta;
        private PreviewZoomControl _zoom;

        private bool IsDirty => draft != null && !draft.IsSameAs(saved);
        private static bool CanWrite => !EditorApplication.isPlayingOrWillChangePlaymode;
        private string DraftLabel => draft.DisplayName.Trim().Length > 0 ? draft.DisplayName.Trim() : "New request";

        [MenuItem(RequestStudioConfig.MenuPath)]
        private static void Open() => GetWindow<RequestStudioWindow>("Requests Studio");

        private void OnEnable()
        {
            saveChangesMessage = "This request has unsaved changes. Save them?";
            EditorApplication.projectChanged += OnProjectChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= OnProjectChanged;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        }

        // NOTE: GameConfig's party limits may have been edited while the window was in the background.
        private void OnFocus()
        {
            if (_card == null)
                return;

            _partyRules.Refresh();
            _card.ShowPartyLimits();
            RefreshMeta();
        }

        // Unity's close prompt → Save. NOTE: An invalid request isn't saved, so the window stays open.
        public override void SaveChanges()
        {
            if (TrySave())
                base.SaveChanges();
        }

        private void CreateGUI()
        {
            _repository.Reload();
            _partyRules.Refresh();

            _list = new RequestListPane(OnPicked, OnNew);
            _card = new RequestCardView(_partyRules, OnDraftEdited, status => _meta.SetStatus(status));
            _meta = new RequestMetaPane(OnDraftEdited, () => TrySave(), Revert, Delete);

            VisualElement editor = new()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            editor.Add(BuildToolbar());
            editor.Add(_card.Root);
            editor.Add(_meta.Root);

            TwoPaneSplitView split = new(0, RequestStudioConfig.ListWidth, TwoPaneSplitViewOrientation.Horizontal)
                {
                    style =
                    {
                        flexGrow = 1
                    }
                };
            split.Add(_list.Root);
            split.Add(editor);
            rootVisualElement.Add(split);

            _list.SetRequests(_repository.Requests);

            if (!hasDraft || draft == null || saved == null)
                StartNew();
            else
                ShowDraft();
        }

        // Zoom (Fit / slider) on the left; the font the card is drawn with on the right.
        private Toolbar BuildToolbar()
        {
            Toolbar toolbar = new();
            _zoom = new PreviewZoomControl(_card.Root, fitZoom, zoom, value => _card.SetZoom(value), (fit, manual) =>
            {
                fitZoom = fit;
                zoom = manual;
            });
            toolbar.Add(_zoom.Root);
            toolbar.Add(new ToolbarSpacer { flex = true });

            var font = GameFont.Asset;
            Label fontLabel = new(font ? $"Font: {font.name}" : "Font: editor default — game font not found")
                {
                    style =
                    {
                        unityTextAlign = TextAnchor.MiddleLeft,
                        paddingRight = 6
                    }
                };
            if (!font)
                fontLabel.style.color = RequestStudioConfig.OverLimit;
            toolbar.Add(fontLabel);
            return toolbar;
        }

        #region Flow

        private void OnPicked(RequestData data)
        {
            if (!data || (!draft.IsNew && data.name == draft.Id))
                return;

            if (!ConfirmLeave())
            {
                _list.Select(draft.IsNew ? null : draft.Id); // Canceled: keep the current row highlighted.
                return;
            }
            Load(RequestDraft.FromAsset(data), $"Editing '{data.name}'.");
        }

        private void OnNew()
        {
            if (ConfirmLeave())
                StartNew();
        }

        // NOTE: Asks before unsaved changes are lost: Save (only if valid), Discard, or Cancel (false = stay).
        private bool ConfirmLeave()
        {
            if (!IsDirty)
                return true;

            var choice = EditorUtility.DisplayDialogComplex("Unsaved request", $"'{DraftLabel}' has unsaved changes.",
                                                            "Save", "Cancel", "Discard");
            return choice switch
            {
                0 => TrySave(),
                2 => true,
                _ => false
            };
        }

        private void StartNew()
        {
            Load(RequestDraft.CreateNew(_partyRules.Default(RequestStudioConfig.DefaultRank)), "New request — type on the card.");
            _card.FocusName();
        }

        private void Load(RequestDraft next, string status)
        {
            draft = next;
            saved = next.Clone();
            hasDraft = true;
            ShowDraft();
            _meta.SetStatus(status);
        }

        private void ShowDraft()
        {
            _card.Bind(draft);
            _list.Select(draft.IsNew ? null : draft.Id);
            RefreshMeta();
        }

        private bool TrySave()
        {
            if (!CanWrite)
            {
                _meta.SetStatus("Can't save in Play Mode.");
                return false;
            }

            var id = SavedId();
            var problems = RequestDraftValidator.Problems(draft, id, _partyRules.For(draft.Rank), _repository);
            if (problems.Count > 0)
            {
                _meta.SetStatus($"Not saved — {problems[0]}");
                RefreshMeta();
                return false;
            }

            var asset = _repository.Save(draft.ToRow(id));
            _list.SetRequests(_repository.Requests);
            Load(RequestDraft.FromAsset(asset), $"Saved '{id}' — RequestDatabase has {_repository.Requests.Count} requests.");
            return true;
        }

        private void Revert()
        {
            if (!IsDirty)
                return;

            draft = saved.Clone();
            ShowDraft();
            _meta.SetStatus("Changes reverted.");
        }

        private void Delete()
        {
            if (draft.IsNew || !CanWrite)
                return;

            var id = draft.Id;
            if (!EditorUtility.DisplayDialog("Delete request",
                    $"Delete '{DraftLabel}' ({id})?\n\nIts asset is deleted and it leaves RequestDatabase. " +
                    "Saves holding it drop it when they load.", "Delete", "Cancel"))
                return;

            if (!_repository.Delete(id))
            {
                _meta.SetStatus($"Couldn't delete '{id}'.");
                return;
            }

            _list.SetRequests(_repository.Requests);
            StartNew();
            _meta.SetStatus($"Deleted '{id}'.");
        }

        #endregion

        #region Refresh

        private void OnDraftEdited()
        {
            _meta.SetStatus(string.Empty);
            RefreshMeta();
        }

        private void RefreshMeta()
        {
            if (_meta == null || draft == null)
                return;

            var id = SavedId();
            var problems = RequestDraftValidator.Problems(draft, id, _partyRules.For(draft.Rank), _repository);
            hasUnsavedChanges = IsDirty;
            _meta.Show(draft, id, problems, IsDirty, CanWrite, _partyRules.HasConfig);
        }

        // An existing request keeps its ID; a new one uses the typed ID, or "request_" + its name.
        private string SavedId()
        {
            if (!draft.IsNew)
                return draft.Id;
            return string.IsNullOrWhiteSpace(draft.Id)
                ? RequestIdGenerator.Generate(draft.DisplayName, _repository)
                : draft.Id;
        }

        // NOTE: Assets changed outside the studio (or by our own save). If the open request's asset is gone, its content is
        // kept as unsaved so Save recreates it instead of writing to a missing asset.
        private void OnProjectChanged()
        {
            if (_list == null || draft == null)
                return;

            _repository.Reload();
            _list.SetRequests(_repository.Requests);

            if (!draft.IsNew && !_repository.Exists(draft.Id))
            {
                draft.MarkUnsaved();
                _meta.SetStatus($"'{draft.Id}' was deleted outside the studio — Save recreates it.");
            }

            _list.Select(draft.IsNew ? null : draft.Id);
            RefreshMeta();
        }

        private void OnPlayModeChanged(PlayModeStateChange change) => RefreshMeta();

        #endregion
    }
}