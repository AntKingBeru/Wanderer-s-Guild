using System;
using System.Linq;

namespace WanderersGuild.EditorTools.Studio
{
    public static class RequestSearch
    {
        public static bool Matches(RequestData data, string query)
        {
            if (!data)
                return false;
            if (string.IsNullOrWhiteSpace(query))
                return true;

            var text = $"{data.name} {data.DisplayName} {data.Objective} {data.Category} {data.Source} rank {data.RecommendedRank}";
            return query.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}