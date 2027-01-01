// Item ranks: an item starts at its unlock rank, each rank-up cost moves it one letter, and it never passes the guild's rank.
namespace WanderersGuild
{
    public static class ItemRanks
    {
        public const string AtTop = "It's at its highest rank.";

        // The highest rank this item type can reach (its unlock rank plus one per rank-up cost, at most National).
        public static GuildRank Highest(PlaceableData data)
        {
            if (!data)
                return GuildRank.F;
            var top = (int)data.UnlockRank + data.RankUpCosts.Count;
            return (GuildRank)System.Math.Min(top, (int)GuildRank.National);
        }

        // The next rank and what it costs; false (with the reason) when it's at the top or the guild's rank isn't there yet.
        // NOTE: Cost element "i" moves unlock + "i" to unlock + "i" + 1.
        public static bool TryNext(PlacedItem item, GuildRank guildRank, out GuildRank next, out long cost, out string reason)
        {
            next = item.Rank;
            cost = 0;
            reason = null;
            if ((int)item.Rank >= (int)Highest(item.Data))
            {
                reason = AtTop;
                return false;
            }

            next = (GuildRank)((int)item.Rank + 1);
            cost = System.Math.Max(0L, item.Data.RankUpCosts[(int)item.Rank - (int)item.Data.UnlockRank]);
            if ((int)next > (int)guildRank)
            {
                reason = $"Needs guild rank {next}.";
                return false;
            }
            return true;
        }
    }
}