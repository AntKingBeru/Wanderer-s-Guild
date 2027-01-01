// Structs for the Settings system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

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
    #endregion
}
