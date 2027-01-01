// Structs for the Parties system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Parties
    // A party as stored in game.json.
    [Serializable]
    public struct SavedParty
    {
        [SerializeField] private int id;
        [SerializeField] private string name;
        [SerializeField] private int[] memberIds;
        [SerializeField] private int sharedSuccesses;
        [SerializeField] private int failStreak;
        
        public SavedParty(int id, string name, int[] memberIds, int sharedSuccesses, int failStreak)
        {
            this.id = id;
            this.name = name;
            this.memberIds = memberIds;
            this.sharedSuccesses = sharedSuccesses;
            this.failStreak = failStreak;
        }

        public int Id => id;
        public string Name => name;
        public int[] MemberIds => memberIds ?? Array.Empty<int>();
        public int SharedSuccesses => sharedSuccesses;
        public int FailStreak => failStreak;
    }
    
    // A group's successes together while not in a "party" (forms one at the threshold).
    [Serializable]
    public struct SavedLineup
    {
        [SerializeField] private string key;
        [SerializeField] private int successes;

        public SavedLineup(string key, int successes)
        {
            this.key = key;
            this.successes = successes;
        }

        // Sorted member ids, comma-separated ("3,7,12").
        public string Key => key;
        public int Successes => successes;
    }
    #endregion
}
