// A light item: how its light looks (color, brightness, range, flicker, night only). The Build Studio sets up the
// prefab's Light + InteriorLight from it.
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Light", fileName = "Light")]
    public class LightData : AccentData
    {
        [Header("Light")]
        [Tooltip("Colour, full brightness, range, flicker and night-only. The Build Studio copies it onto the prefab's light.")]
        [SerializeField] private LightLook look = LightLook.Default;

        public override PlaceableKind Kind => PlaceableKind.Light;

        // NOTE: What the prefab's light was built from (InteriorLight.Configure). The game reads the light itself, not this.
        public LightLook Look => look;

#if UNITY_EDITOR
        // Editor-only: the Build Studio writes the look on save.
        public void SetLook(in LightLook value) => look = value;
#endif
    }
}