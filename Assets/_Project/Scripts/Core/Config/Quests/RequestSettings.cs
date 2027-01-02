// Config section for Quests: its values are the RequestSettings asset in Data/Config/Quests, edited in the Game Config window.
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
    public class RequestSettings : ConfigSection
    {
        [Tooltip("The imported RequestDatabase (Database › Load builds it at Assets/_Project/Data/Databases).")]
        [SerializeField] private RequestDatabase database;

        [Tooltip("Most open requests on the board at once.")]
        [SerializeField, Range(1, 30)] private int boardCapacity = 10;

        [Tooltip("New requests each dawn, by reputation level: Despised, Distrusted, Neutral, Respected, Renowned.")]
        [SerializeField] private int[] dawnBatchByReputation = { 1, 2, 2, 3, 3 };

        [Tooltip("Requests up to this many ranks above the guild's rank can appear.")]
        [SerializeField, Range(0, 3)] private int rankAllowance;

        [Tooltip("Sources that only offer requests at or above the minimum reputation level below.")]
        [SerializeField] private RequestSource[] gatedSources = { RequestSource.Kingdom, RequestSource.Nobility };
        [SerializeField] private ReputationLevel gatedSourceMinimumLevel = ReputationLevel.Respected;

        [Tooltip("Reputation change when a request expires unclaimed / when the player dismisses one.")]
        [SerializeField] private int expiryReputation = -2;
        [SerializeField] private int dismissReputation = -1;

        public RequestDatabase Database => database;
        public int BoardCapacity => boardCapacity;
        public int RankAllowance => rankAllowance;
        public int ExpiryReputation => expiryReputation;
        public int DismissReputation => dismissReputation;

        public int BatchSize(ReputationLevel level)
        {
            if (dawnBatchByReputation == null || dawnBatchByReputation.Length == 0)
                return 1;
            return Mathf.Max(0, dawnBatchByReputation[Mathf.Clamp((int)level, 0, dawnBatchByReputation.Length - 1)]);
        }

        public bool IsSourceAllowed(RequestSource source, ReputationLevel level)
        {
            if (gatedSources == null || level >= gatedSourceMinimumLevel)
                return true;
            return Array.IndexOf(gatedSources, source) < 0;
        }
    }
}
