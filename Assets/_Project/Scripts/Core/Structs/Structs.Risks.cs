// Structs for the Risks system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Risks
    // What a quest did to one member: died, or an injury with its recovery days (None = unharmed).
    public readonly struct RiskResult
    {
        public RiskResult(Adventurer adventurer, bool died, InjurySeverity injury, int recoveryDays)
        {
            Adventurer = adventurer;
            Died = died;
            Injury = injury;
            RecoveryDays = recoveryDays;
        }

        public Adventurer Adventurer { get; }
        public bool Died { get; }
        public InjurySeverity Injury { get; }
        public int RecoveryDays { get; }
    }
    #endregion
}
