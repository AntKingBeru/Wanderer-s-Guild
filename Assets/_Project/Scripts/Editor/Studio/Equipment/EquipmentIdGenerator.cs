// Builds a new request's automatic ID from its name: "request_" + the name with spaces as underscores ("request_Wolves_at_Mill"),
// unique among the saved requests ("_2", "_3"… when the name is taken).
using System.Text;

namespace WanderersGuild.EditorTools.Studio
{
    public static class EquipmentIdGenerator
    {
        private const int MaxSuffix = 999;

        public static string Generate(string name, EquipmentRepository repository)
        {
            var id = EquipmentStudioConfig.IdPrefix + Body(name);
            if (!repository.Exists(id))
                return id;

            for (var suffix = 2; suffix <= MaxSuffix; suffix++)
            {
                var candidate = $"{id}_{suffix}";
                if (!repository.Exists(candidate))
                    return candidate;
            }

            // NOTE: Only reached after 999 requests with the same name.
            return $"{id}_{System.Guid.NewGuid():N}";
        }

        // NOTE: Spaces become "_"; anything else an ID (= file name) can't hold — everything but ASCII letters, digits, _ and - —
        // is dropped. Case is kept. Empty → "untitled" (an empty name can't be saved anyway).
        private static string Body(string name)
        {
            StringBuilder body = new();
            foreach (var c in (name ?? string.Empty).Trim())
            {
                switch (c)
                {
                    case ' ':
                        body.Append('_');
                        break;
                    case >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_' or '-':
                        body.Append(c);
                        break;
                }
            }
            return body.Length > 0 ? body.ToString() : "untitled";
        }
    }
}