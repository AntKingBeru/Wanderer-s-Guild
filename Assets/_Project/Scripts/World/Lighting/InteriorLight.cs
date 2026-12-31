// A room or item light that fades in as daylight drops (InteriorLightDirector drives it), or stays on, with an optional
// gentle flicker.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: On a point/spotlight in a room or item prefab. Its authored intensity is the full brightness. Registers only
    // while enabled; disabled → back to the authored intensity (prefabs/ghosts never keep a dimmed value).
    [RequireComponent(typeof(Light))]
    [DisallowMultipleComponent]
    public class InteriorLight : MonoBehaviour
    {
        private static readonly List<InteriorLight> Active = new();

        [Tooltip("On: fades in as daylight drops and out at dawn. Off: always on (the flicker still plays).")]
        [SerializeField] private bool nightOnly = true;
        [Tooltip("Flicker depth (0 = steady, 0.15 = candle).")]
        [SerializeField, Range(0f, LightLook.MaxFlicker)] private float flicker;
        [Tooltip("Flicker speed.")]
        [SerializeField, Min(LightLook.MinFlickerSpeed)] private float flickerSpeed = 6f;

        private Light _light;
        private float _fullIntensity;
        private float _seed;

        public static IReadOnlyList<InteriorLight> All => Active;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _fullIntensity = _light.intensity;
            _seed = Random.value * 100f;
        }

        // NOTE: Applies the director's last strength at once, so a light placed at night lights up immediately.
        private void OnEnable()
        {
            Active.Add(this);
            Apply(InteriorLightDirector.Strength, Time.time);
        }

        private void OnDisable()
        {
            Active.Remove(this);
            if (_light)
            {
                _light.intensity = _fullIntensity;
                _light.enabled = true;
            }
        }

        // Sets the light for this daylight strength (0 off … 1 full); always-on lights ignore it. Flicker varies it over time.
        public void Apply(float strength, float time)
        {
            var level = nightOnly ? strength : 1f;
            var wobble = flicker > 0f ? 1f - flicker * Mathf.PerlinNoise(_seed, time * flickerSpeed) : 1f;
            var intensity = _fullIntensity * level * wobble;

            _light.enabled = intensity > 0.001f;
            _light.intensity = intensity;
        }

#if UNITY_EDITOR
        // Editor-only: the Build Studio sets up a light item's light from its LightData — a point light, no shadows.
        // NOTE: Runs at edit time on prefab assets (Awake hasn't run there); the caller marks the prefab dirty.
        public void Configure(in LightLook look)
        {
            var target = GetComponent<Light>();
            target.type = LightType.Point;
            target.shadows = LightShadows.None;
            target.color = look.Color;
            target.intensity = look.Intensity;
            target.range = look.Range;

            nightOnly = look.NightOnly;
            flicker = look.Flicker;
            flickerSpeed = look.FlickerSpeed;
            _fullIntensity = look.Intensity; // NOTE: Keeps a live (Play Mode) instance consistent on its next Apply.
        }
#endif
    }
}