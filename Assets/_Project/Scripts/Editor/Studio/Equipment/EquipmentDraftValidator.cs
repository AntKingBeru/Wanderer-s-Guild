using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Studio
{
    public static class EquipmentDraftValidator
    {
        private static EquipmentSettings settings = new();
        
        public static List<string> Problems(EquipmentDraft draft, string id, IReadOnlyList<EquipmentData> classes)
        {
            List<string> problems = new();

            var name = draft.DisplayName.Trim();
            // if (name.Any(char.IsWhiteSpace))
            //     problems.Add("Name: no spaces.");
            NameLimit.Check(TextLimits.EquipmentName, name, problems);

            CheckGrowth(draft, problems);
            
            return problems;
        }
        
        // A missing or odd class sheet, and what saving does to the classes that upgrade from this one.
        public static List<string> Warnings(EquipmentDraft draft, IReadOnlyList<EquipmentData> equipments)
        {
            List<string> warnings = new();
            // SheetFrames.Warn(draft.Equip, "equipment sheet", AvatarFrame.Size, warnings);
            // if (draft.IsNew)
            //     return warnings;
            return warnings;
        }
        
        // NOTE: The spread must use exactly the class's own points per level (1–9).
        private static void CheckGrowth(EquipmentDraft draft, List<string> problems)
        {
            var totalBudget = settings.StatBudget(draft.Rank, draft.TwoHanded);
            if(draft.Stats.Total > totalBudget)
            {
                problems.Add("Used budget is greater than total budget.");
            }
        }
    }
}