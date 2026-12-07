// Quest trip length (pure): rolls a departing party's outcome and how long they're away — the likelier the result, the sooner
// they're back — plus the ranges the previews show.
using UnityEngine;

namespace WanderersGuild
{
    public static class QuestTiming
    {
        // Rolls the outcome with this success chance, then the trip for that outcome.
        public static (bool success, long minutes) Roll(RequestData request, float chance, QuestSettings settings)
        {
            var success = Random.value < chance;
            var otherChance = success ? 1f - chance : chance;
            var variation = 1f + Random.Range(-settings.TripVariation, settings.TripVariation);
            return (success, TripMinutes(request, otherChance, variation, settings));
        }

        // NOTE: otherChance = the chance of the outcome that DIDN'T happen (a 90% quest that succeeded: 0.1 → a short trip).
        // Days = request Duration × (base share + chance share × otherChance) × variation; at least MinTripMinutes.
        public static long TripMinutes(RequestData request, float otherChance, float variation, QuestSettings settings)
        {
            var share = settings.TripBaseShare + settings.TripChanceShare * Mathf.Clamp01(otherChance);
            var minutes = (double)request.DurationDays * GameCalendar.MinutesPerDay * share * Mathf.Max(0f, variation);
            return System.Math.Max(settings.MinTripMinutes, (long)System.Math.Round(minutes));
        }

        // Shortest and longest trip for a party with this chance (either outcome, any variation).
        public static (long min, long max) Range(RequestData request, float chance, QuestSettings settings)
        {
            var clamped = Mathf.Clamp01(chance);
            return Between(request, Mathf.Min(clamped, 1f - clamped), Mathf.Max(clamped, 1f - clamped), settings);
        }

        // Before a party is known: across every chance the game allows (MinChance…MaxChance).
        public static (long min, long max) Range(RequestData request, QuestSettings settings) =>
            Between(request, Mathf.Min(settings.MinChance, 1f - settings.MaxChance),
                    Mathf.Max(settings.MaxChance, 1f - settings.MinChance), settings);

        private static (long min, long max) Between(RequestData request, float lowOther, float highOther, QuestSettings settings)
        {
            var variation = settings.TripVariation;
            return (TripMinutes(request, lowOther, 1f - variation, settings),
                    TripMinutes(request, highOther, 1f + variation, settings));
        }
    }
}