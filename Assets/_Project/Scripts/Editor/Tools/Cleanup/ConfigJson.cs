// Fills a config asset from C1's exported JSON, and lists the exported members that didn't come through the same.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigJson
    {
        public static void Fill(Object asset, string json)
        {
            JsonAssetPreloader.Preload(json); // NOTE: First — every reference must point at an asset already in memory.
            var wrapper = WrapperKey(asset, json);
            EditorJsonUtility.FromJsonOverwrite(wrapper == null ? json : $"{{\"{wrapper}\":{json}}}", asset);
        }

        /// <returns>The exported keys whose value on the asset differs (or is missing); empty = identical.</returns>
        public static List<string> Differences(Object asset, string json)
        {
            var expected = JsonMembers.Split(json);
            var actual = Payload(asset, json);
            if (expected == null || actual == null)
                return new List<string> { "(JSON unreadable)" };

            var values = new Dictionary<string, string>();
            foreach (var member in actual)
                values.TryAdd(member.Key, member.Value);

            return expected.Where(member => !values.TryGetValue(member.Key, out var value) || value != member.Value)
                .Select(member => member.Key).ToList();
        }

        // NOTE: EditorJsonUtility wraps a UnityEngine.Object's fields in one member named after its native type
        // ({"MonoBehaviour":{…}}), while the export (a plain class then) has none. Found by writing the asset once; null = no wrapper.
        private static string WrapperKey(Object asset, string json)
        {
            var own = JsonMembers.Split(EditorJsonUtility.ToJson(asset));
            var exported = JsonMembers.Split(json);
            if (own is not { Count: 1 } || !own[0].Value.StartsWith("{"))
                return null;
            return exported != null && exported.Any(member => member.Key == own[0].Key) ? null : own[0].Key;
        }

        private static List<KeyValuePair<string, string>> Payload(Object asset, string json)
        {
            var own = JsonMembers.Split(EditorJsonUtility.ToJson(asset));
            return WrapperKey(asset, json) == null ? own : JsonMembers.Split(own[0].Value);
        }
    }
}