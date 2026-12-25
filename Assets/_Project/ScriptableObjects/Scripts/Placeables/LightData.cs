// A light source (its light comes from the prefab — InteriorLight, as the room lights use today).
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Light", fileName = "Light")]
    public class LightData : AccentData
    {
        public override PlaceableKind Kind => PlaceableKind.Light;
    }
}