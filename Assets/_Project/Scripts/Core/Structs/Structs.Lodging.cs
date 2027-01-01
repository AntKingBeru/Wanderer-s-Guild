// Structs for the Lodging system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Lodging
    // Which bed an adventurer sleeps in, as stored in game.json (the bed's item id).
    [Serializable]
    public struct SavedBed
    {
        [SerializeField] private int adventurerId;
        [SerializeField] private int bedId;

        public SavedBed(int adventurerId, int bedId)
        {
            this.adventurerId = adventurerId;
            this.bedId = bedId;
        }
        
        public int AdventurerId => adventurerId;
        public int BedId => bedId;
    }
    #endregion
}
