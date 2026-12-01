using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardScaler
    {
        private readonly List<Action<float>> _rules = new();

        public float Zoom { get; private set; } = 1f;

        // Runs the rule now and on every later zoom change.
        public void Add(Action<float> rule)
        {
            _rules.Add(rule);
            rule(Zoom);
        }

        public void SetZoom(float zoom)
        {
            Zoom = Mathf.Max(1f, zoom);
            foreach (var rule in _rules)
                rule(Zoom);
        }
    }
}