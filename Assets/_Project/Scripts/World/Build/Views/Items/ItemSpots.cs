// Ties the activity spots inside an item's model to that item, so its room and station can find them.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemSpots
    {
        private static readonly List<ActivitySpot> Found = new();

        // NOTE: Inactive children too — a spot switched on later still knows its item.
        public static void Attach(GameObject model, int itemId)
        {
            if (!model)
                return;
            model.GetComponentsInChildren(true, Found);
            foreach (var spot in Found)
                spot.AttachToItem(itemId);
            Found.Clear();
        }
    }
}