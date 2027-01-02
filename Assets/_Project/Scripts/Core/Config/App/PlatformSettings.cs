// Config section for Platform: its values are the PlatformSettings asset in Data/Config/App, edited in the Game Config window.
using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    public class PlatformSettings : ConfigSection
    {
        [Tooltip("Editor only: show the web build's Options and menus (no window settings, no Quit). Saves still go to disk.")]
        [SerializeField] private bool simulateWebInEditor;

        [Tooltip("Web build: the folder in the browser's storage (IndexedDB) for saves and settings. Keep it fixed — renaming " +
                 "it loses every web player's saves.")]
        [SerializeField] private string webStorageFolder = "WanderersGuild";

        public bool SimulateWebInEditor => simulateWebInEditor;
        public string WebStorageFolder => string.IsNullOrWhiteSpace(webStorageFolder) ? "WanderersGuild" : webStorageFolder.Trim();
    }
}
