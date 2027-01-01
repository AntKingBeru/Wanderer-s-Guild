// A decoration: looks only.
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Decoration", fileName = "Decoration")]
    public class DecorationData : AccentData
    {
        public override PlaceableKind Kind => PlaceableKind.Decoration;
    }
}