// Config section for Save Slots: its values are the SaveSlotSettings asset in Data/Config/App, edited in the Game Config window.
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
    public class SaveSlotSettings : ConfigSection
    {
        [Tooltip("Number of save slots (one guild per slot).")]
        [SerializeField, Range(1, 10)] private int slotCount = 5;

        [Tooltip("Folder inside Application.persistentDataPath holding one sub-folder per slot.")]
        [SerializeField] private string rootFolder = "saves";
        [SerializeField] private string headerFileName = "header.json";
        [SerializeField] private string thumbnailFileName = "thumbnail.png";

        [Tooltip("The full game state of a slot (time, play time, and later every system's data).")]
        [SerializeField] private string gameFileName = "game.json";

        [Tooltip("Pixel size of slot thumbnails (shown at 32×18 UI pixels).")]
        [SerializeField] private Vector2Int thumbnailSize = new(64, 36);

        [Tooltip("Scene a new guild starts in.")]
        [SerializeField] private SceneId newGameScene = SceneId.Intro;

        [Tooltip("Scene a loaded guild opens in.")]
        [SerializeField] private SceneId loadedGameScene = SceneId.Game;

        [Tooltip("How the real-world save time is shown (.NET date/time format).")]
        [SerializeField] private string savedAtFormat = "yyyy-MM-dd HH:mm";

        public int SlotCount => slotCount;
        public string RootFolder => string.IsNullOrWhiteSpace(rootFolder) ? "saves" : rootFolder;
        public string HeaderFileName => headerFileName;
        public string ThumbnailFileName => thumbnailFileName;
        public string GameFileName => string.IsNullOrWhiteSpace(gameFileName) ? "game.json" : gameFileName;
        public Vector2Int ThumbnailSize => thumbnailSize;
        public SceneId NewGameScene => newGameScene;
        public SceneId LoadedGameScene => loadedGameScene;
        public string SavedAtFormat => savedAtFormat;
    }
}
