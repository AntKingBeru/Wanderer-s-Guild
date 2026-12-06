using System;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Memento — the window keeps a Clone() of the last saved state; IsSameAs reports unsaved changes and Revert copies
    // the clone back. [Serializable] so an edit in progress survives script reloads.
    [Serializable]
    public sealed class RequestDraft : IStudioDraft<RequestDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private string description = string.Empty;
        [SerializeField] private GuildRank rank = RequestStudioConfig.DefaultRank;
        [SerializeField] private int partySize = 1;
        [SerializeField] private QuestCategory category = RequestStudioConfig.DefaultCategory;
        [SerializeField] private RequestSource source = RequestStudioConfig.DefaultSource;
        [SerializeField] private int gold = RequestStudioConfig.DefaultReward;
        [SerializeField] private int durationDays = RequestStudioConfig.DefaultDurationDays;

        // The asset's ID (= file name). For a new request: the ID typed in the studio, or empty for an automatic one.
        public string Id { get => id; set => id = value ?? string.Empty; }

        // True until saved (or once its asset was deleted outside the studio).
        public bool IsNew => isNew;

        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public string Description { get => description; set => description = value ?? string.Empty; }
        public GuildRank Rank { get => rank; set => rank = value; }
        public int PartySize { get => partySize; set => partySize = value; }
        public QuestCategory Category { get => category; set => category = value; }
        public RequestSource Source { get => source; set => source = value; }
        public int Gold { get => gold; set => gold = value; }
        public int DurationDays { get => durationDays; set => durationDays = value; }

        public static RequestDraft CreateNew(int partySize) => new() { partySize = partySize };

        // NOTE: The ID is the asset's file name — what the repository (and the importer) key requests by.
        public static RequestDraft FromAsset(RequestData data) => new()
        {
            id = data.name,
            isNew = false,
            displayName = data.DisplayName ?? string.Empty,
            description = data.Objective ?? string.Empty,
            rank = data.RecommendedRank,
            partySize = data.RecommendedPartySize,
            category = data.Category,
            source = data.Source,
            gold = data.Reward.Gold,
            durationDays = data.DurationDays
        };

        public RequestDraft Clone() => (RequestDraft)MemberwiseClone();

        // Keeps the content but treats it as unsaved (its asset is gone); Save recreates it under the same ID.
        public void MarkUnsaved() => isNew = true;

        public bool IsSameAs(RequestDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName &&
            description == other.description && rank == other.rank && partySize == other.partySize &&
            category == other.category && source == other.source && gold == other.gold &&
            durationDays == other.durationDays;

        // NOTE: Name trimmed, trailing blanks dropped from the description. Reuses the importer's row type, so the asset is
        // filled by the same RequestData.ApplyImport as before.
        public RequestImportRow ToRow(string savedId) =>
            new(savedId, displayName.Trim(), description.TrimEnd(), category, rank, source, partySize, new RewardData(gold),
                durationDays);
    }
}