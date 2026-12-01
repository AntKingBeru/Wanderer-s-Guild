// What the shared studio window needs from a draft: its ID, whether it's saved yet, a name for prompts, and a snapshot to
// compare with for unsaved changes (the Memento the window keeps).
namespace WanderersGuild.EditorTools.Studio
{
    public interface IStudioDraft<TDraft> where TDraft : class
    {
        // The asset's ID (= file name). For a new draft: the typed ID, or empty for an automatic one.
        string Id { get; set; }

        // True until saved (or once its asset was deleted outside the studio).
        bool IsNew { get; }
        string DisplayName { get; }

        TDraft Clone();
        bool IsSameAs(TDraft other);

        // Keeps the content but treats it as unsaved (its asset is gone); Save recreates it under the same ID.
        void MarkUnsaved();
    }
}