// Structs for the Advancement system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Advancement
    // Whether an adventurer can start a class trial now: the classes they can choose, the fee, or why not.
    public readonly struct AdvancementCheck
    {
        private AdvancementCheck(bool canAdvance, bool atCap, IReadOnlyList<ClassData> options, long fee, string reason)
        {
            CanAdvance = canAdvance;
            IsAtClassCap = atCap;
            Options = options;
            Fee = fee;
            Reason = reason;
        }

        public bool CanAdvance { get; }

        // True when they've reached their class's level and rank caps (advancement is the way forward).
        public bool IsAtClassCap { get; }

        // The upgrades the guild's rank allows (empty when blocked).
        public IReadOnlyList<ClassData> Options { get; }
        public long Fee { get; }
        public string Reason { get; }

        public static AdvancementCheck NotAtCap() => new(false, false, Array.Empty<ClassData>(), 0, string.Empty);
        public static AdvancementCheck Blocked(long fee, string reason) => new(false, true, Array.Empty<ClassData>(), fee, reason);
        public static AdvancementCheck Eligible(IReadOnlyList<ClassData> options, long fee) => new(true, true, options, fee, string.Empty);
    }
    #endregion
}
