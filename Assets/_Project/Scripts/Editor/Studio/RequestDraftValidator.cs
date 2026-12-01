using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class RequestDraftValidator
    {
        // NOTE: The sheet's rule — letters, digits, _ or -, with at least one letter (the ID becomes a file name).
        private static readonly Regex IdPattern = new("^(?=.*[A-Za-z])[A-Za-z0-9_-]+$");

        /// <summary>Everything that stops a save (empty = OK). savedId = the ID it would be saved under.</summary>
        public static List<string> Problems(RequestDraft draft, string savedId, Vector2Int partyLimits, RequestRepository repository)
        {
            List<string> problems = new();

            var name = draft.DisplayName.Trim();
            if (name.Length == 0)
                problems.Add("Name is empty.");
            else if (!TextLimits.RequestTitle.Fits(name, out var nameUsed))
                problems.Add($"Name uses {TextLimits.RequestTitle.Usage(nameUsed)}.");

            if (string.IsNullOrWhiteSpace(draft.Description))
                problems.Add("Description is empty.");
            else if (!TextLimits.RequestObjective.Fits(draft.Description, out var linesUsed))
                problems.Add($"Description uses {TextLimits.RequestObjective.Usage(linesUsed)}.");

            if (draft.PartySize < partyLimits.x || draft.PartySize > partyLimits.y)
                problems.Add($"Party of {draft.PartySize} is outside {partyLimits.x}–{partyLimits.y} for rank {draft.Rank}.");
            if (draft.Gold < 0 || draft.Gold > RequestStudioConfig.MaxReward)
                problems.Add($"Reward must be 0–{RequestStudioConfig.MaxReward} gold.");
            if (draft.ExpirationDays < 1 || draft.ExpirationDays > RequestStudioConfig.MaxExpirationDays)
                problems.Add($"Expiry must be 1–{RequestStudioConfig.MaxExpirationDays} days.");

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