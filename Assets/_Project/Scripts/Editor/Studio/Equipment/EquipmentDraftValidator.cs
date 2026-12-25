using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class EquipmentDraftValidator
    {
        // NOTE: The sheet's rule — letters, digits, _ or -, with at least one letter (the ID becomes a file name).
        private static readonly Regex IdPattern = new("^(?=.*[A-Za-z])[A-Za-z0-9_-]+$");

        /// <summary>Everything that stops a save (empty = OK). savedId = the ID it would be saved under.</summary>
        public static List<string> Problems(EquipmentDraft draft, string savedId, EquipmentRepository repository)
        {
            List<string> problems = new();

            var name = draft.DisplayName.Trim();
            if (name.Length == 0)
                problems.Add("Name is empty.");
            else if (!TextLimits.EquipmentName.Fits(name, out var nameUsed))
                problems.Add($"Name uses {TextLimits.EquipmentName.Usage(nameUsed)}.");

            // if (string.IsNullOrWhiteSpace(draft.Description))
            //     problems.Add("Description is empty.");
            // else if (!TextLimits.RequestObjective.Fits(draft.Description, out var linesUsed))
            //     problems.Add($"Description uses {TextLimits.RequestObjective.Usage(linesUsed)}.");
            
            if (!draft.IsNew)
                return problems;

            if (!IdPattern.IsMatch(savedId ?? string.Empty))
                problems.Add("ID: letters, digits, _ or - only, with at least one letter.");
            else if (repository.Exists(savedId))
                problems.Add($"ID '{savedId}' is already used.");
            return problems;
        }
    }
}