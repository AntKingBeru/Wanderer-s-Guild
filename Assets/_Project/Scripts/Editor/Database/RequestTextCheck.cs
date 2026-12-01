// Text-length check for requests: name (12 characters at 12px), description (4 lines of 24 at 8px) and "Category · Origin".
using System;
using WanderersGuild;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Database
{
    public sealed class RequestTextCheck : ITextLengthCheck
    {
        public int Run(Action<string, Object> report)
        {
            var count = 0;
            foreach (var data in TextLengthValidator.LoadAll<RequestData>())
            {
                TextLengthValidator.Check(TextLimits.RequestTitle, data.DisplayName, data.Id, data, report);
                TextLengthValidator.Check(TextLimits.RequestObjective, data.Objective, data.Id, data, report);

                // NOTE: Built from the enums, so it only fails if a longer category or origin name is added.
                TextLengthValidator.Check(TextLimits.RequestMeta, RequestFormatter.CategoryAndSource(data), data.Id, data, report);
                count += 3;
            }
            return count;
        }
    }
}