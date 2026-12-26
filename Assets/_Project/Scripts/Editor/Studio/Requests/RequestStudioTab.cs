// The Data Studio's Requests tab: browse, search, create, edit and delete requests on a preview card typed on directly; Save
// writes the RequestData asset and rebuilds RequestDatabase.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: [Serializable] and held by DataStudioWindow, so the request being edited (and its saved state) and the zoom settings
    // survive script reloads. Everything else is rebuilt by Build.
    [Serializable]
    public sealed class RequestStudioTab : IStudioTab
    {
        [SerializeField] private RequestDraft draft;
        [SerializeField] private RequestDraft saved;
        [SerializeField] private bool hasDraft;
        [SerializeField] private bool fitZoom = true;
        [SerializeField] private int zoom = RequestStudioConfig.DefaultZoom;

        [NonSerialized] private RequestRepository _repository;
        [NonSerialized] private PartySizeRules _partyRules;
        [NonSerialized] private StudioListPane<RequestData> _list;
        [NonSerialized] private RequestCardView _card;
        [NonSerialized] private RequestMetaPane _meta;
        [NonSerialized] private PreviewZoomControl _zoom;
        [NonSerialized] private Action _onStateChanged;

        public string Title => "Requests";
        public bool IsDirty => draft != null && !draft.IsSameAs(saved);
        public string DirtyLabel => $"request '{DraftLabel}'";

        private bool IsBuilt => _meta != null;
        private static bool CanWrite => !EditorApplication.isPlayingOrWillChangePlaymode;
        private string DraftLabel => draft.DisplayName.Trim().Length > 0 ? draft.DisplayName.Trim() : "New request";

        public VisualElement Build(Action onStateChanged)
        {
            _onStateChanged = onStateChanged;
            _repository = new RequestRepository();
            _partyRules = new PartySizeRules();
            _repository.Reload();
            _partyRules.Refresh();

            _list = new StudioListPane<RequestData>("requests", data => RankFormatter.BadgeLabel(data.RecommendedRank),
                data => data.DisplayName, SearchTextOf, data => data.Objective, OnPicked,
                OnNew, DeleteAssets, "Matches ID, name, description, category, origin and rank.");
            _card = new RequestCardView(_partyRules, OnDraftEdited, status => _meta.SetStatus(status));
            _meta = new RequestMetaPane(OnDraftEdited, () => TrySave(), Revert, DeleteOpen);

            VisualElement editor = new() { style = { flexGrow = 1 } };
            editor.Add(BuildToolbar());
            editor.Add(_card.Root);
            editor.Add(_meta.Root);

            TwoPaneSplitView split = new(0, RequestStudioConfig.ListWidth, TwoPaneSplitViewOrientation.Horizontal)
            {
                style = { flexGrow = 1 }
            };
            split.Add(_list.Root);
            split.Add(editor);

            _list.SetItems(_repository.Requests);
            if (!hasDraft || draft == null || saved == null)
                StartNew();
            else
                ShowDraft();
            return split;
        }

        // NOTE: GameConfig's party limits may have been edited while the window was in the background or on another tab.
        public void OnFocused()
        {
            if (!IsBuilt)
                return;

            _partyRules.Refresh();
            _card.ShowPartyLimits();
            RefreshMeta();
        }

        // NOTE: Assets changed outside the studio (or by our own save). If the open request's asset is gone, its content is
        // kept as unsaved so Save recreates it instead of writing to a missing asset.
        public void OnProjectChanged()
        {
            if (!IsBuilt || draft == null)
                return;

            _repository.Reload();
            _list.SetItems(_repository.Requests);

            if (!draft.IsNew && !_repository.Exists(draft.Id))
            {
                draft.MarkUnsaved();
                _meta.SetStatus($"'{draft.Id}' was deleted outside the studio — Save recreates it.");
            }

            _list.Select(draft.IsNew ? null : draft.Id);
            RefreshMeta();
        }

        public void OnPlayModeChanged() => RefreshMeta();

        public bool TrySave()
        {
            if (!IsBuilt)
                return false;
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
            _list.SetItems(_repository.Requests);
            Load(RequestDraft.FromAsset(asset), $"Saved '{id}' — RequestDatabase has {_repository.Requests.Count} requests.");
            return true;
        }

        // Zoom (Fit / slider) on the left; the font the card is drawn with on the right.
        private Toolbar BuildToolbar()
        {
            Toolbar toolbar = new();
            _zoom = new PreviewZoomControl(_card.Root, new Vector2(RequestCardLayout.CardWidth, RequestCardLayout.CardHeight),
                fitZoom, zoom, value => _card.SetZoom(value), (fit, manual) =>
            {
                fitZoom = fit;
                zoom = manual;
            });
            toolbar.Add(_zoom.Root);
            toolbar.Add(new ToolbarSpacer { flex = true });

            var font = GameFont.Asset;
            Label fontLabel = new(font ? $"Font: {font.name}" : "Font: editor default — game font not found")
            {
                style = { unityTextAlign = TextAnchor.MiddleLeft, paddingRight = 6 }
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

        private void Revert()
        {
            if (!IsDirty)
                return;

            draft = saved.Clone();
            ShowDraft();
            _meta.SetStatus("Changes reverted.");
        }

                // What the list's search matches besides the ID (as the old request search did).
        private static string SearchTextOf(RequestData data) =>
            $"{data.DisplayName} {data.Objective} {data.Category} {data.Source} rank {data.RecommendedRank}";

        // The meta pane's Delete: the open request.
        private void DeleteOpen()
        {
            if (draft.IsNew)
                return;

            var asset = _repository.Find(draft.Id);
            if (!asset)
            {
                _meta.SetStatus($"Couldn't find '{draft.Id}'.");
                return;
            }
            DeleteAssets(new[] { asset });
        }

        // NOTE: One prompt and one delete for the lot; the open request among them → a new draft afterward.
        private void DeleteAssets(IReadOnlyList<RequestData> requests)
        {
            if (!CanWrite)
            {
                _meta.SetStatus("Can't delete in Play Mode.");
                return;
            }

            var targets = requests.Where(data => data).Distinct().ToList();
            if (targets.Count == 0)
                return;

            var openIncluded = !draft.IsNew &&
                               targets.Any(data => string.Equals(data.name, draft.Id, StringComparison.OrdinalIgnoreCase));
            var labels = targets.Select(data => $"'{data.DisplayName}' ({data.name})").ToList();
            var details = targets.Count == 1 ? "Saves holding it drop it when they load." : "Saves holding them drop them when they load.";
            if (!DeletePrompt.Confirm("request", "requests", labels, details, openIncluded && IsDirty))
                return;

            var deleted = _repository.DeleteMany(targets);
            _list.SetItems(_repository.Requests);
            if (openIncluded && !_repository.Exists(draft.Id))
                StartNew();
            else
                ShowDraft();
            _meta.SetStatus(DeletePrompt.Result(deleted, targets.Count, "requests"));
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
            if (!IsBuilt || draft == null)
                return;

            var id = SavedId();
            var problems = RequestDraftValidator.Problems(draft, id, _partyRules.For(draft.Rank), _repository);
            _meta.Show(draft, id, problems, IsDirty, CanWrite, _partyRules.HasConfig);
            _onStateChanged?.Invoke();
        }

        // An existing request keeps its ID; a new one uses the typed ID, or "request_" + its name.
        private string SavedId()
        {
            if (!draft.IsNew)
                return draft.Id;
            return string.IsNullOrWhiteSpace(draft.Id) ? RequestIdGenerator.Generate(draft.DisplayName, _repository) : draft.Id;
        }
        #endregion
    }
}