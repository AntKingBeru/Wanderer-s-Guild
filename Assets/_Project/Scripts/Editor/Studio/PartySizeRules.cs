using UnityEditor;
using UnityEngine;
using WanderersGuild.EditorTools.Database;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Adapter — GameConfig has no Instance in Edit Mode, so the prefab asset is read directly (like the Parallax
    // Preview). Limits are also capped at RequestData's 1–7.
    public sealed class PartySizeRules
    {
        // NOTE: QuestSettings' code defaults, used only when no GameConfig prefab is found.
        private static readonly Vector2Int FallbackLower = new(1, 5);
        private static readonly Vector2Int FallbackHigher = new(1, 7);
        private const GuildRank FallbackHigherFrom = GuildRank.B;

        private GameConfig _config;

        public bool HasConfig => _config;

        // Finds the prefab again (window opened or refocused — the limits may have been edited).
        public void Refresh() => _config = FindConfigPrefab();

        // x = smallest, y = largest party for a request of this rank.
        public Vector2Int For(GuildRank rank)
        {
            var limits = _config ? _config.Quests.PartySizeLimits(rank)
                : rank >= FallbackHigherFrom ? FallbackHigher : FallbackLower;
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

        private static GameConfig FindConfigPrefab()
        {
            foreach (var guid in AssetDatabase.FindAssets("GameConfig t:Prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab && prefab.TryGetComponent(out GameConfig config))
                    return config;
            }
            return null;
        }
    }
}