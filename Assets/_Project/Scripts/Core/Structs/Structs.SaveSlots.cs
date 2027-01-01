// Structs for the Save Slots system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Save Slots
    // One slot as read from disk. Header == null unless State is Ready.
    public readonly struct SaveSlotInfo
    {
        public SaveSlotInfo(int index, SaveSlotState state, SaveSlotHeader header)
        {
            Index = index;
            State = state;
            Header = header;
        }

        public int Index { get; }
        public SaveSlotState State { get; }
        public SaveSlotHeader Header { get; }
    }
    #endregion
}
