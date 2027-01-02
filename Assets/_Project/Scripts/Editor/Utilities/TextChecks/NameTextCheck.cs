// Text-length check for adventurer names on the quest note's member line: Max Name Length and every given name, + " · Lv 99".
using System;
using UnityEngine;
using WanderersGuild.EditorTools.ConfigTools;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Utilities.TextChecks
{
    public sealed class NameTextCheck : ITextLengthCheck
    {
        private const string LevelSuffix = " · Lv 99";

        // NOTE: A given name is never shortened (only an added family name/epithet is dropped), so each one is checked on its
        // own. Max Name Length comes from the Adventurer Settings asset (no scene needed).
        public int Run(Action<string, Object> report)
        {
            var count = 0;
            if (EditorConfig.TryGet(out AdventurerSettings adventurers))
            {
                var longest = new string('W', adventurers.MaxNameLength) + LevelSuffix;
                TextLengthValidator.Check(TextLimits.NoteMember, longest, "Game Config › Adventurers › Max Name Length", adventurers, report);
                count++;
            }
            else
            {
                Debug.Log("[Text] No Adventurer Settings asset in the Config Set — the Max Name Length check was skipped.");
            }

            foreach (var list in TextLengthValidator.LoadAll<AdventurerNameList>())
            {
                foreach (var given in list.GivenNames)
                {
                    if (string.IsNullOrWhiteSpace(given))
                        continue;
                    TextLengthValidator.Check(TextLimits.NoteMember, given.Trim() + LevelSuffix, list.name, list, report);
                    count++;
                }
            }
            return count;
        }
    }
}