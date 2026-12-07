// Shared Data Studio tab for assets edited on a preview card (Template Method): list on the left (one or several selected), the
// zoomable card, and ID / problems / warnings / Save · Revert · Delete below. Classes and Species use it.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: The draft fields live on the concrete tab (Unity doesn't reliably serialize fields typed by a generic parameter);
    // only the zoom settings are serialized here. Everything else is rebuilt by Build.
    [Serializable]
    public abstract class CardStudioTab<TDraft, TAsset> : IStudioTab
        where TDraft : class, IStudioDraft<TDraft>
        where TAsset : ScriptableObject
    {
        [SerializeField] private bool fitZoom = true;
        [SerializeField] private int zoom = RequestStudioConfig.DefaultZoom;

        [NonSerialized] private StudioListPane<TAsset> _list;
        [NonSerialized] private StudioFooter _footer;
        [NonSerialized] private PreviewZoomControl _zoom;
        [NonSerialized] private Action _onStateChanged;
        [NonSerialized] private AssetStore<TAsset> _store;

        protected AssetStore<TAsset> Store => _store;

        #region Subclass hooks
        protected abstract TDraft Draft { get; set; }
        protected abstract TDraft Saved { get; set; }
        protected abstract bool HasDraft { get; set; }

        public abstract string Title { get; }

        // "class" / "classes" for prompts, status and the list's count; IdPrefix starts automatic IDs.
        protected abstract string Noun { get; }
        protected abstract string PluralNoun { get; }
        protected abstract string IdPrefix { get; }

        protected abstract AssetStore<TAsset> CreateStore();
        protected abstract TDraft CreateNewDraft();
        protected abstract TDraft DraftFrom(TAsset asset);

        // Writes the draft into its asset (created or updated) and returns it.
        protected abstract TAsset Write(TDraft draft, string id);

        // The card: its backdrop element, its size in UI px (Fit zoom), zoom, showing a draft, and where typing starts.
        protected abstract VisualElement BuildCard();
        protected abstract Vector2 CardSize { get; }
        protected abstract void SetCardZoom(int value);
        protected abstract void ShowInCard(TDraft draft);
        protected virtual void FocusCard() { }

        // Problems block saving, warnings don't. (An empty name and the ID rules are checked here already.)
        protected abstract List<string> Problems(TDraft draft, string id);
        protected virtual List<string> Warnings(TDraft draft, string id) => new();

        // List rows: optional badge (null = none), title, extra search text, tooltip.
        protected virtual string BadgeOf(TAsset asset) => null;
        protected abstract string TitleOf(TAsset asset);
        protected abstract string SearchTextOf(TAsset asset);
        protected virtual string TooltipOf(TAsset asset) => string.Empty;

        // Extra lines for the delete prompt about these assets (one or several), and tidying up other assets before they go.
        protected virtual string DeleteDetails(IReadOnlyList<TAsset> assets) => string.Empty;
        protected virtual void OnDeleting(IReadOnlyList<TAsset> assets) { }
        #endregion

        public bool IsDirty => Draft != null && !Draft.IsSameAs(Saved);
        public string DirtyLabel => $"{Noun} '{DraftLabel}'";

        protected static bool CanWrite => !EditorApplication.isPlayingOrWillChangePlaymode;

        // The ID the draft saves under: its own once saved; otherwise the typed one, or prefix + name.
        protected string CurrentId =>
            !Draft.IsNew ? Draft.Id
            : string.IsNullOrWhiteSpace(Draft.Id) ? StudioIds.FromName(IdPrefix, Draft.DisplayName, _store.Exists)
            : Draft.Id;

        private bool IsBuilt => _footer != null;
        private string DraftLabel => Draft.DisplayName.Trim().Length > 0 ? Draft.DisplayName.Trim() : $"New {Noun}";

        public VisualElement Build(Action onStateChanged)
        {
            _onStateChanged = onStateChanged;
            _store = CreateStore();
            _store.Reload();

            _list = new StudioListPane<TAsset>(PluralNoun, BadgeOf, TitleOf, SearchTextOf, TooltipOf, OnPicked, OnNew, DeleteAssets);
            _footer = new StudioFooter(Noun, OnIdEdited, () => TrySave(), Revert, DeleteOpen);
            var card = BuildCard();

            VisualElement editor = new() { style = { flexGrow = 1 } };
            editor.Add(BuildToolbar(card));
            editor.Add(card);
            editor.Add(_footer.Root);

            TwoPaneSplitView split = new(0, DataStudioConfig.ListWidth, TwoPaneSplitViewOrientation.Horizontal)
            {
                style = { flexGrow = 1 }
            };
            split.Add(_list.Root);
            split.Add(editor);

            _list.SetItems(_store.Assets);
            if (!HasDraft || Draft == null || Saved == null)
                StartNew();
            else
                ShowDraft();
            return split;
        }

        public void OnFocused()
        {
            if (IsBuilt)
                RefreshFooter();
        }

        // NOTE: Assets changed outside the studio (or by our own save). If the open draft's asset is gone, its content is kept as
        // unsaved so Save recreates it. The card is re-shown, so choices built from other assets stay current.
        public void OnProjectChanged()
        {
            if (!IsBuilt || Draft == null)
                return;

            _store.Reload();
            _list.SetItems(_store.Assets);

            if (!Draft.IsNew && !_store.Exists(Draft.Id))
            {
                Draft.MarkUnsaved();
                _footer.SetStatus($"'{Draft.Id}' was deleted outside the studio — Save recreates it.");
            }

            ShowInCard(Draft);
            _list.Select(Draft.IsNew ? null : Draft.Id);
            RefreshFooter();
        }

        public void OnPlayModeChanged() => RefreshFooter();

        public bool TrySave()
        {
            if (!IsBuilt)
                return false;
            if (!CanWrite)
            {
                _footer.SetStatus("Can't save in Play Mode.");
                return false;
            }

            var id = CurrentId;
            var problems = AllProblems(id);
            if (problems.Count > 0)
            {
                _footer.SetStatus($"Not saved — {problems[0]}");
                RefreshFooter();
                return false;
            }

            var asset = Write(Draft, id);
            _list.SetItems(_store.Assets);
            Load(DraftFrom(asset), $"Saved '{id}' ({_store.Assets.Count} {PluralNoun} in the database).");
            return true;
        }

        // The card calls this after writing an edit into the draft.
        protected void DraftEdited()
        {
            _footer.SetStatus(string.Empty);
            RefreshFooter();
        }

        // A note from the card (e.g. a refused edit).
        protected void SetStatus(string text) => _footer?.SetStatus(text);

        // Zoom (Fit / slider) on the left; the font the card is drawn with on the right.
        private Toolbar BuildToolbar(VisualElement card)
        {
            Toolbar toolbar = new();
            _zoom = new PreviewZoomControl(card, CardSize, fitZoom, zoom, SetCardZoom, (fit, manual) =>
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
        private void OnPicked(TAsset asset)
        {
            if (!asset || (!Draft.IsNew && IsOpen(asset)))
                return;

            if (!ConfirmLeave())
            {
                _list.Select(Draft.IsNew ? null : Draft.Id); // Canceled: keep the current row highlighted.
                return;
            }
            Load(DraftFrom(asset), $"Editing '{asset.name}'.");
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

            var choice = EditorUtility.DisplayDialogComplex($"Unsaved {Noun}", $"'{DraftLabel}' has unsaved changes.",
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
            Load(CreateNewDraft(), $"New {Noun} — type on the card.");
            FocusCard();
        }

        private void Load(TDraft next, string status)
        {
            Draft = next;
            Saved = next.Clone();
            HasDraft = true;
            ShowDraft();
            _footer.SetStatus(status);
        }

        private void ShowDraft()
        {
            ShowInCard(Draft);
            _list.Select(Draft.IsNew ? null : Draft.Id);
            RefreshFooter();
        }

        private void Revert()
        {
            if (!IsDirty)
                return;

            Draft = Saved.Clone();
            ShowDraft();
            _footer.SetStatus("Changes reverted.");
        }

        // The footer's Delete: the open asset.
        private void DeleteOpen()
        {
            if (Draft.IsNew)
                return;

            var asset = _store.Find(Draft.Id);
            if (!asset)
            {
                _footer.SetStatus($"Couldn't find '{Draft.Id}'.");
                return;
            }
            DeleteAssets(new[] { asset });
        }

        // NOTE: One prompt and one delete for the lot (the list's Delete, or the footer's). The open asset among them → a new draft
        // afterward. Otherwise, an unedited open draft is reloaded (OnDeleting may have rewritten its asset, e.g. a cleared
        // upgrade link); an edited one is kept as it is.
        private void DeleteAssets(IReadOnlyList<TAsset> assets)
        {
            if (!CanWrite)
            {
                _footer.SetStatus("Can't delete in Play Mode.");
                return;
            }

            var targets = assets.Where(asset => asset).Distinct().ToList();
            if (targets.Count == 0)
                return;

            var openIncluded = !Draft.IsNew && targets.Any(IsOpen);
            var labels = targets.Select(asset => $"'{TitleOf(asset)}' ({asset.name})").ToList();
            if (!DeletePrompt.Confirm(Noun, PluralNoun, labels, DeleteDetails(targets), openIncluded && IsDirty))
                return;

            OnDeleting(targets);
            var deleted = _store.DeleteMany(targets);
            _list.SetItems(_store.Assets);

            var open = Draft.IsNew ? null : _store.Find(Draft.Id);
            if (openIncluded && !open)
                StartNew();
            else if (open && !IsDirty)
                Load(DraftFrom(open), string.Empty);
            else
                ShowDraft();

            _footer.SetStatus(DeletePrompt.Result(deleted, targets.Count, PluralNoun));
        }

        private bool IsOpen(TAsset asset) => string.Equals(asset.name, Draft.Id, StringComparison.OrdinalIgnoreCase);

        private void OnIdEdited(string id)
        {
            if (Draft == null)
                return;

            Draft.Id = id;
            DraftEdited();
        }
        #endregion

        #region Refresh
        private void RefreshFooter()
        {
            if (!IsBuilt || Draft == null)
                return;

            var id = CurrentId;
            _footer.Show(Draft.Id, Draft.IsNew, id, AllProblems(id), Warnings(Draft, id), IsDirty, CanWrite);
            _onStateChanged?.Invoke();
        }

        private List<string> AllProblems(string id)
        {
            List<string> problems = new();
            if (Draft.DisplayName.Trim().Length == 0)
                problems.Add("Name is empty.");
            problems.AddRange(Problems(Draft, id));

            if (!Draft.IsNew)
                return problems;

            if (!StudioIds.IsValid(id))
                problems.Add("ID: letters, digits, _ or - only, with at least one letter.");
            else if (_store.Exists(id))
                problems.Add($"ID '{id}' is already used.");
            return problems;
        }
        #endregion
    }
}