// Quest maths (pure): terms, who qualifies, appeal, category profile, difficulty, member/party power, success chance.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class QuestCalculator
    {
        // Defaults for a request: default share, its recommended rank and party size (clamped to the limits).
        public static QuestTerms DefaultTerms(RequestData request, QuestSettings settings) =>
            ClampTerms(new QuestTerms(settings.DefaultRewardShare, request.RecommendedRank, request.RecommendedPartySize),
                       request, settings);

        // Snaps share to its step and range, minimum rank to one below…one above the request's rank,
        // party size to the quest rank's limits.
        public static QuestTerms ClampTerms(QuestTerms terms, RequestData request, QuestSettings settings)
        {
            var ranks = settings.MinRankLimits(request.RecommendedRank);
            var minRank = terms.MinRank < ranks.lowest ? ranks.lowest : terms.MinRank > ranks.highest ? ranks.highest : terms.MinRank;

            var sizes = settings.PartySizeLimits(request.RecommendedRank);
            return new QuestTerms(settings.SnapShare(terms.RewardSharePercent), minRank,
                                  Mathf.Clamp(terms.PartySize, sizes.x, sizes.y));
        }

        public static bool Qualifies(Adventurer adventurer, Quest quest) => adventurer.Rank >= quest.Terms.MinRank;

        // Offered gold per member ÷ what the adventurer's rank expects (affinity makes the offer look bigger). ≥ 1 = willing.
        public static float Appeal(Adventurer adventurer, Quest quest, QuestSettings settings) =>
            Appeal(adventurer, quest, settings, quest.GoldPerMember);

        // The same appeal test at a given gold per member (e.g. after a potion share cut).
        public static float Appeal(Adventurer adventurer, Quest quest, QuestSettings settings, int goldPerMember)
        {
            var offered = goldPerMember * QuestAffinity.AppealFactor(adventurer, quest.Request.Category, settings);
            return offered / settings.ExpectedGold(adventurer.Rank);
        }

        // The stats a request's quest leans on. NOTE: Every category reads GameConfig › Quests › Category Profiles for now; Dungeon
        // requests bring their own stats later (only this method changes).
        public static CategoryProfile ProfileFor(RequestData request, QuestSettings settings) => settings.Profile(request.Category);

        // One member's difficulty for the request's rank (QuestDifficulty) × its recommended party size.
        public static float Difficulty(RequestData request, GameConfig config) =>
            QuestDifficulty.PerMember(request.RecommendedRank, config) * request.RecommendedPartySize;

        // How well a stat block fits the profile (weighted average; also used to value gear).
        public static float StatScore(StatBlock stats, CategoryProfile profile, QuestSettings settings) =>
            StatScoring.Weighted(stats, profile.Preferred, profile.NotPreferred, settings.PreferredWeight, settings.NotPreferredWeight);

        // NOTE: Weighted stats (incl. gear) × (1 + Well fed + teamwork + morale) — the bonuses add, then multiply once. Affinity is a
        // chance bonus (QuestAffinity), not power.
        public static float MemberPower(Adventurer adventurer, CategoryProfile profile, QuestSettings settings) =>
            StatScore(adventurer.Stats, profile, settings) *
            (1f + adventurer.WellFedBonus + adventurer.TeamworkBonus + adventurer.MoraleBonus);

        public static float PartyPower(IEnumerable<Adventurer> members, CategoryProfile profile, QuestSettings settings) =>
            members.Sum(member => MemberPower(member, profile, settings));

        // chanceAtEven at power = difficulty, moving chancePerRatio per 1.0 of power ÷ difficulty; plus a flat bonus (potions +
        // affinity) added before clamping.
        public static float SuccessChance(float partyPower, float difficulty, QuestSettings settings, float flatBonus = 0f)
        {
            if (difficulty <= 0f)
                return settings.MaxChance;

            var ratio = partyPower / difficulty;
            var chance = settings.ChanceAtEven + (ratio - 1f) * settings.ChancePerRatio + flatBonus;
            return Mathf.Clamp(chance, settings.MinChance, settings.MaxChance);
        }
    }
}