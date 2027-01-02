// Party-size limits for the Request Studio: Quest Settings › Party Size Limits from the config asset, capped at RequestData's 1–7.
using UnityEngine;
using WanderersGuild.EditorTools.Database;
using WanderersGuild.EditorTools.ConfigTools;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Adapter — GameConfig has no Instance in Edit Mode, so the Quest Settings asset is read directly.
    public sealed class PartySizeRules
    {
        private QuestSettings _quests;

        // False when the Config Set has no Quest Settings (the limits then come from QuestSettings' code defaults).
        public bool HasConfig { get; private set; }

        // Looks the asset up again (window opened or refocused — the Config Set may have changed).
        public void Refresh()
        {
            HasConfig = EditorConfig.TryGet(out _quests);
            if (!HasConfig)
                _quests = EditorConfig.Get<QuestSettings>(); // NOTE: The code-defaults stand-in (logged once).
        }

        // x = smallest, y = largest party for a request of this rank.
        public Vector2Int For(GuildRank rank)
        {
            if (!_quests)
                Refresh();

            var limits = _quests.PartySizeLimits(rank);
            var max = Mathf.Clamp(limits.y, 1, RequestStudioConfig.MaxPartySize);
            return new Vector2Int(Mathf.Clamp(limits.x, 1, max), max);
        }

        public int Clamp(int size, GuildRank rank)
        {
            var limits = For(rank);
            return Mathf.Clamp(size, limits.x, limits.y);
        }

        // The importer's default by rank (F–E 2 … S–National 5), kept within the limits.
        public int Default(GuildRank rank) => Clamp(DatabaseImportConfig.DefaultPartySize(rank), rank);
    }
}