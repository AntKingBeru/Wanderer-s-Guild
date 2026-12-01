// Text-length check for class and species names (TextLimits.ClassName / SpeciesName — 10 and 8 characters, spaces included).
using System;
using WanderersGuild;
using Object = UnityEngine.Object;

namespace Editor
{
    public sealed class AdventurerDataTextCheck : ITextLengthCheck
    {
        public int Run(Action<string, Object> report)
        {
            var count = 0;
            foreach (var data in TextLengthValidator.LoadAll<ClassData>())
            {
                TextLengthValidator.Check(TextLimits.ClassName, data.DisplayName, data.Id, data, report);
                count++;
            }

            foreach (var data in TextLengthValidator.LoadAll<SpeciesData>())
            {
                TextLengthValidator.Check(TextLimits.SpeciesName, data.DisplayName, data.Id, data, report);
                count++;
            }
            return count;
        }
    }
}