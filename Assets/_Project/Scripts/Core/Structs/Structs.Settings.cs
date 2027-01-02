// Structs for the Settings system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    #region Settings
    // The display settings that change the screen itself (and so need the keep prompt). Width/height 0 = native.
    public readonly struct ScreenModeSnapshot : IEquatable<ScreenModeSnapshot>
    {
        public ScreenModeSnapshot(int width, int height, WindowModeSetting windowMode, int monitorIndex)
        {
            Width = width;
            Height = height;
            WindowMode = windowMode;
            MonitorIndex = monitorIndex;
        }

        public int Width { get; }
        public int Height { get; }
        public WindowModeSetting WindowMode { get; }
        public int MonitorIndex { get; }

        public ScreenModeSnapshot WithResolution(int width, int height) => new(width, height, WindowMode, MonitorIndex);
        public ScreenModeSnapshot WithWindowMode(WindowModeSetting windowMode) => new(Width, Height, windowMode, MonitorIndex);
        public ScreenModeSnapshot WithMonitor(int monitorIndex) => new(Width, Height, WindowMode, monitorIndex);

        public bool Equals(ScreenModeSnapshot other) =>
            Width == other.Width && Height == other.Height && WindowMode == other.WindowMode && MonitorIndex == other.MonitorIndex;

        public override bool Equals(object obj) => obj is ScreenModeSnapshot other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Width, Height, (int)WindowMode, MonitorIndex);
    }

    // One line of the Options › Controls list: what it does, the action its keys come from, and optional key text.
    [Serializable]
    public struct ControlEntry
    {
        [SerializeField] private string label;
        [SerializeField] private InputActionReference action;
        [Tooltip("Shown instead of the action's own key text (e.g. \"WASD / Arrows\"). Empty = read from the action.")]
        [SerializeField] private string keysOverride;
        [Tooltip("Which tutorial controls card lists it (Camera, Time, Menus, Building).")]
        [SerializeField] private ControlGroup group;

        public string Label => label;
        public ControlGroup Group => group;

        // NOTE: From the action itself (so future rebinding updates it), unless an override is given.
        public string KeysText()
        {
            if (!string.IsNullOrWhiteSpace(keysOverride))
                return keysOverride;

            var inputAction = action != null ? action.action : null;
            return inputAction != null ? inputAction.GetBindingDisplayString() : "-";
        }
    }
    #endregion
}
