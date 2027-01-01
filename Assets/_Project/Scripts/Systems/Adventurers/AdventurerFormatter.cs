// Display strings for adventurers: given name, species · class, rank · level, XP, rank progress, stats, wealth, affinities, gear, status, promotion hint.
using System.Text;
using System.Globalization;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class AdventurerFormatter
    {
        // The given name — a full name's first word ("Dagny Ironfoot" → "Dagny"). NOTE: Names are generated as one-word given
        // names plus an optional family name or epithet, so the first word is always the given name.
        public static string GivenName(string fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return string.Empty;

            var space = fullName.IndexOf(' ');
            return space < 0 ? fullName : fullName[..space];
        }
        
        public static string SpeciesAndClass(Adventurer adventurer) =>
            $"{adventurer.Species.DisplayName} · {adventurer.Class.DisplayName}";

        public static string RankAndLevel(Adventurer adventurer) => $"Rank {adventurer.Rank} · Level {adventurer.Level}";

        public static string ShortLevel(Adventurer adventurer) => $"Lv {adventurer.Level}";

        // "XP 1,200 / 2,700" toward the next level; "XP MAX" at the highest level; "XP: rank cap" until the next promotion.
        public static string Experience(Adventurer adventurer, ExperienceTable table)
        {
            if (adventurer.Level >= adventurer.MaxLevel)
                return "XP MAX";
            if (adventurer.IsAtLevelCap)
                return "XP: rank cap";

            var next = table.ThresholdFor(adventurer.Level + 1);
            return $"XP {Number(adventurer.Experience)} / {Number(next)}";
        }

        // "Rank 2.5/5", or "Rank MAX" at the highest rank.
        public static string RankProgress(Adventurer adventurer, PromotionSettings settings) =>
            adventurer.Rank >= GuildRank.National
                ? "Rank MAX"
                : $"Rank {adventurer.RankProgress.ToString("0.#", CultureInfo.InvariantCulture)}/" +
                  $"{settings.ProgressRequired.ToString("0.#", CultureInfo.InvariantCulture)}";

        // Bar fill 0–1 (full at the highest rank).
        public static float RankProgressFill(Adventurer adventurer, PromotionSettings settings) =>
            adventurer.Rank >= GuildRank.National ? 1f : adventurer.RankProgress / settings.ProgressRequired;

        public static string StatsTop(StatBlock stats) => StatLabels.Line(stats, 0, 3);
        public static string StatsBottom(StatBlock stats) => StatLabels.Line(stats, 3, 3);

        public static string Wealth(Adventurer adventurer) => $"Wealth: {Number(adventurer.Wealth)}g";

        // "Good at: Combat, Escort, Gathering" — the class's categories, then the species' (if it isn't one of them).
        public static string Affinities(Adventurer adventurer)
        {
            List<QuestCategory> categories = new(adventurer.Class.CategoryAffinities);
            if (!categories.Contains(adventurer.Species.Affinity))
                categories.Add(adventurer.Species.Affinity);

            return categories.Count == 0 ? "Good at: —" : $"Good at: {string.Join(", ", categories)}";
        }

        // "Gear: Sword, Shield, Leather Armor" (slot order), or "Gear: —".
        public static string Gear(Adventurer adventurer)
        {
            StringBuilder text = new("Gear: ");
            var any = false;
            foreach (var item in adventurer.Equipment.Worn)
            {
                if (any)
                    text.Append(", ");
                text.Append(item.DisplayName);
                any = true;
            }
            return any ? text.ToString() : "Gear: —";
        }

        // "Status: Idle" / "Signed up" / "On quest" / "In exam (back 1d)" / "Injured (serious, 3d)", plus
        // " · Well fed (+6%)" when fed.
        public static string Status(Adventurer adventurer, long nowMinutes)
        {
            var status = adventurer.Status switch
            {
                AdventurerStatus.SignedUp => "Status: Signed up",
                AdventurerStatus.OnQuest => "Status: On quest",
                AdventurerStatus.InExam =>
                    $"Status: In exam (back {RequestFormatter.TimeLeft(System.Math.Max(0L, adventurer.ExamReturnsAtMinutes - nowMinutes))})",
                AdventurerStatus.Injured => InjuredStatus(adventurer, nowMinutes),
                AdventurerStatus.Returning =>
                    $"Status: Returning (back {RequestFormatter.TimeLeft(System.Math.Max(0L, adventurer.ReturningUntilMinutes - nowMinutes))})",
                AdventurerStatus.InTrial =>
                    $"Status: In trial ({TrialClassName(adventurer)}, back " +
                    $"{RequestFormatter.TimeLeft(System.Math.Max(0L, adventurer.TrialReturnsAtMinutes - nowMinutes))})",
                _ => "Status: Idle"
            };

            return adventurer.IsWellFed
                ? $"{status} · Well fed (+{UnityEngine.Mathf.RoundToInt(adventurer.WellFedBonus * 100f)}%)"
                : status;
        }

        // "Status: Injured (serious, 2d)", plus " · Infirmary ×1.5" while lying in an infirmary bed — the time shown is at that
        // patient's speed right now.
        private static string InjuredStatus(Adventurer adventurer, long nowMinutes)
        {
            var speed = InfirmaryCare.SpeedFor(adventurer.Id);
            var left = System.Math.Max(0L, adventurer.InjuredUntilMinutes - nowMinutes);
            if (speed > 1f)
                left = (long)System.Math.Ceiling(left / speed);

            var status = $"Status: Injured ({adventurer.Injury.ToString().ToLowerInvariant()}, {RequestFormatter.TimeLeft(left)})";
            return speed > 1f ? $"{status} · Infirmary ×{speed:0.#}" : status;
        }

        // "Rank E exam ready: 50g", or why not.
        public static string PromotionHint(PromotionCheck check) =>
            check.CanPromote ? $"Rank {check.Target} exam ready: {check.Fee:N0}g" : check.Reason;
        
        // NOTE: At most 8 characters — the roster's status column is a fixed 38px (monogram at 12px = 4.5px per character),
        // so every row's class icon and class name line up.
        public static string RowStatus(Adventurer adventurer) => adventurer.Status switch
        {
            AdventurerStatus.SignedUp => "Applied",
            AdventurerStatus.OnQuest => "On quest",
            AdventurerStatus.InExam => "In exam",
            AdventurerStatus.Injured => "Injured",
            AdventurerStatus.Returning => "Homeward",
            AdventurerStatus.InTrial => "In trial",
            _ => null
        };

        private static string Number(long value) => value.ToString("N0", CultureInfo.InvariantCulture);
        
        private static string TrialClassName(Adventurer adventurer) =>
            AdventurerManager.HasInstance && AdventurerManager.Instance.TryGetClass(adventurer.TrialClassId, out var c)
                ? c.DisplayName
                : adventurer.TrialClassId;
    }
}