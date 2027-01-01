// Structs for the Equipment system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Equipment
    // An item as the Data Studio saves it (EquipmentData.ApplyRecord).
    public readonly struct EquipmentRecord
    {
        public EquipmentRecord(string id, string displayName, Sprite icon, EquipmentType type, bool twoHanded, StatBlock stats,
            int price, int armoryLevel, GuildRank rank)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Type = type;
            TwoHanded = twoHanded;
            Stats = stats;
            Price = price;
            ArmoryLevel = armoryLevel;
            Rank = rank;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public EquipmentType Type { get; }
        public bool TwoHanded { get; }
        public StatBlock Stats { get; }
        public int Price { get; }
        public int ArmoryLevel { get; }
        public GuildRank Rank { get; }
    }
    #endregion
}
