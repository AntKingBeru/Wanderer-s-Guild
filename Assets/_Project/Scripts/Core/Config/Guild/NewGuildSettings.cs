// Config section for Guild: its values are the NewGuildSettings asset in Data/Config/Guild, edited in the Game Config window.
using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    public class NewGuildSettings : ConfigSection
    {
        [SerializeField, Range(1, 40)] private int nameMinLength = 1;
        [SerializeField, Range(1, 40)] private int nameMaxLength = 20;

        [Tooltip("Rank, in-game date and gold a new guild starts with.")]
        [SerializeField] private GuildRank startingRank = GuildRank.F;
        [SerializeField] private GameDateStamp startingDate = new(1, 1, 1);
        [SerializeField, Min(0)] private long startingGold = 1100;

        public int NameMinLength => Mathf.Clamp(nameMinLength, 1, NameMaxLength);
        public int NameMaxLength => Mathf.Max(1, nameMaxLength);
        public GuildRank StartingRank => startingRank;
        public GameDateStamp StartingDate => startingDate;
        public long StartingGold => startingGold;
    }
}
