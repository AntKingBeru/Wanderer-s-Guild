// Shared window for the data studios (Template Method): a searchable list on the left, the subclass's form on the right, and
// ID / problems / warnings / Save · Revert · Delete below. Handles unsaved-change prompts, Play Mode and outside changes.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public abstract class StudioWindow<TDraft, TAsset> : EditorWindow
        where TDraft : class, IStudioDraft<TDraft>
        where TAsset : ScriptableObject
    {
        private StudioListPane<TAsset> _list;
        private StudioFooter _footer;

        protected AssetStore<TAsset> Store { get; private set; }

        #region Subclass hooks

        // NOTE: The serialized draft fields live on the concrete window (Unity serializes them reliably there), exposed here.
        protected abstract TDraft Draft { get; set; }
        protected abstract TDraft Saved { get; set; }
        protected abstract bool HasDraft { get; set; }

        // "class" / "classes" for prompts, status and the list's count; IdPrefix starts automatic IDs.
        protected abstract string Noun { get; }
        protected abstract string PluralNoun { get; }
        protected abstract string IdPrefix { get; }

        protected abstract AssetStore<TAsset> CreateStore();
        protected abstract TDraft CreateNewDraft();
        protected abstract TDraft DraftFrom(TAsset asset);

        // Writes the draft into its asset (created or updated) and returns it.
        protected abstract TAsset Write(TDraft draft, string id);

        protected abstract VisualElement BuildForm();
        protected abstract void ShowInForm(TDraft draft);
        protected virtual void FocusForm() { }

        // Problems block saving, warnings don't. (Empty names and ID rules are checked here already.)
        protected abstract List<string> Problems(TDraft draft, string id);
        protected virtual List<string> Warnings(TDraft draft, string id) => new();

        // List rows: optional badge (null = none), title, extra search text, tooltip.
        protected virtual string BadgeOf(TAsset asset) => null;
        protected abstract string TitleOf(TAsset asset);
        protected abstract string SearchTextOf(TAsset asset);
        protected virtual string TooltipOf(TAsset asset) => string.Empty;

        // Other data the form reads (e.g. equipment); re-read on open, focus and asset changes.
        protected virtual void ReloadExtras() { }

        // Runs after every footer refresh (e.g. a line in the form derived from the draft).
        protected virtual void AfterRefresh(string id) { }

        // Extra lines for the delete prompt, and tidying up before the asset is deleted.
        protected virtual string DeleteDetails(TAsset asset) => string.Empty;
        protected virtual void OnDeleting(TAsset asset) { }

        #endregion

        protected bool IsDirty => Draft != null && !Draft.IsSameAs(Saved);
        protected static bool CanWrite => !EditorApplication.isPlayingOrWillChangePlaymode;

        // The ID the draft saves under: its own once saved; otherwise the typed one, or prefix + name.
        protected string CurrentId =>
            !Draft.IsNew ? Draft.Id
            : string.IsNullOrWhiteSpace(Draft.Id) ? StudioIds.FromName(IdPrefix, Draft.DisplayName, Store.Exists)
            : Draft.Id;

        private string DraftLabel => Draft.DisplayName.Trim().Length > 0 ? Draft.DisplayName.Trim() : $"New {Noun}";

        protected void OnEnable()
        {
            saveChangesMessage = $"This {Noun} has unsaved changes. Save them?";
            EditorApplication.projectChanged += OnProjectChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        protected void OnDisable()
        {
            EditorApplication.projectChanged -= OnProjectChanged;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        }

        // NOTE: Only re-reads extras and warnings — the form isn't rebuilt here, so the click that focused the window lands.
        protected void OnFocus()
        {
            if (_footer == null)
                return;

            ReloadExtras();
            RefreshFooter();
        }

        // Unity's close prompt → Save. NOTE: An invalid draft isn't saved, so the window stays open.
        public override void SaveChanges()
        {
            if (TrySave())
                base.SaveChanges();
        }

        protected void CreateGUI()
        {
            Store = CreateStore();
            Store.Reload();
            ReloadExtras();

            _list = new StudioListPane<TAsset>(PluralNoun, BadgeOf, TitleOf, SearchTextOf, TooltipOf, OnPicked, OnNew);
            _footer = new StudioFooter(Noun, OnIdEdited, () => TrySave(), Revert, Delete);

            ScrollView form = new(ScrollViewMode.Vertical)
            {
                style =
                {
                    flexGrow = 1
                }
            };
            form.Add(BuildForm());

            VisualElement editor = new()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            editor.Add(form);
            editor.Add(_footer.Root);

            TwoPaneSplitView split = new(0, DataStudioConfig.ListWidth, TwoPaneSplitViewOrientation.Horizontal)
                {
                    style =
                    {
                        flexGrow = 1
                    }
                };
            split.Add(_list.Root);
            split.Add(editor);
            rootVisualElement.Add(split);

            _list.SetItems(Store.Assets);

            if (!HasDraft || Draft == null || Saved == null)
                StartNew();
            else
                ShowDraft();
        }

        // Forms call this after writing an edit into the draft.
        protected void DraftEdited()
        {
            _footer.SetStatus(string.Empty);
            RefreshFooter();
        }

        #region Flow
        private void OnPicked(TAsset asset)
        {
            if (!asset || (!Draft.IsNew && asset.name == Draft.Id))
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
            Load(CreateNewDraft(), $"New {Noun}.");
            FocusForm();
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
            ShowInForm(Draft);
            _list.Select(Draft.IsNew ? null : Draft.Id);
            RefreshFooter();
        }

        private bool TrySave()
        {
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
            _list.SetItems(Store.Assets);
            Load(DraftFrom(asset), $"Saved '{id}' ({Store.Assets.Count} {PluralNoun} in the database).");
            return true;
        }

        private void Revert()
        {
            if (!IsDirty)
                return;

            Draft = Saved.Clone();
            ShowDraft();
            _footer.SetStatus("Changes reverted.");
        }

        private void Delete()
        {
            if (Draft.IsNew || !CanWrite)
                return;

            var id = Draft.Id;
            var asset = Store.Find(id);
            if (!asset)
            {
                _footer.SetStatus($"Couldn't find '{id}'.");
                return;
            }

            var details = DeleteDetails(asset);
            var message = $"Delete '{DraftLabel}' ({id})?\n\nIts asset is deleted and it leaves the database." +
                          (details.Length > 0 ? $"\n\n{details}" : string.Empty);
            if (!EditorUtility.DisplayDialog($"Delete {Noun}", message, "Delete", "Cancel"))
                return;

            OnDeleting(asset);
            if (!Store.Delete(id))
            {
                _footer.SetStatus($"Couldn't delete '{id}'.");
                return;
            }

            _list.SetItems(Store.Assets);
            StartNew();
            _footer.SetStatus($"Deleted '{id}'.");
        }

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
            if (_footer == null || Draft == null)
                return;

            var id = CurrentId;
            hasUnsavedChanges = IsDirty;
            _footer.Show(Draft.Id, Draft.IsNew, id, AllProblems(id), Warnings(Draft, id), IsDirty, CanWrite);
            AfterRefresh(id);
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
            else if (Store.Exists(id))
                problems.Add($"ID '{id}' is already used.");
            return problems;
        }

        // NOTE: Assets changed outside the studio (or by our own save). If the open draft's asset is gone, its content is kept
        // as unsaved so Save recreates it instead of writing to a missing asset.
        private void OnProjectChanged()
        {
            if (_list == null || Draft == null)
                return;

            Store.Reload();
            ReloadExtras();
            _list.SetItems(Store.Assets);

            if (!Draft.IsNew && !Store.Exists(Draft.Id))
            {
                Draft.MarkUnsaved();
                _footer.SetStatus($"'{Draft.Id}' was deleted outside the studio — Save recreates it.");
            }

            ShowInForm(Draft);
            _list.Select(Draft.IsNew ? null : Draft.Id);
            RefreshFooter();
        }

        private void OnPlayModeChanged(PlayModeStateChange change) => RefreshFooter();
        #endregion
    }
}