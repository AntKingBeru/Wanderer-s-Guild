// Config section for Build: its values are the BuildSettings asset in Data/Config/Build, edited in the Game Config window.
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
    public class BuildSettings : ConfigSection
    {
        [Tooltip("Hand-made room part assets until the Build Studio exists (walls, doors, the guild door).")]
        [SerializeField] private RoomPartDatabase roomParts;

        [Tooltip("Hand-made item assets until the Build Studio exists (room stations, furniture, decorations, lights).")]
        [SerializeField] private PlaceableDatabase placeables;

        [Tooltip("Id of the plain wall that fills the guild door's old place when the guild door is moved.")]
        [SerializeField] private string plainWallId = "part_wall";

        [Tooltip("Cells the guild may build on (x, y = min corner). Width and height should be multiples of Module Cells.")]
        [SerializeField] private RectInt area = new(-60, -60, 120, 120);

        [Tooltip("Cells along one wall model — walls, doors and the guild door are all this long. Must match the models.")]
        [SerializeField, Min(1)] private int moduleCells = 4;

        [Tooltip("Share of what was paid for a room part that comes back when it's removed or replaced.")]
        [SerializeField, Range(0f, 1f)] private float roomPartRefund = 1f;

        [Tooltip("Share of what was paid for a room station, furniture, decoration or light that comes back when it's removed.")]
        [SerializeField, Range(0f, 1f)] private float itemRefund = 0.5f;

        [Tooltip("The room parts a new guild starts with (captured from the design scene with a Starting Layout Designer).")]
        [SerializeField] private StartingLayoutData startingLayout;

        public RoomPartDatabase RoomParts => roomParts;
        public PlaceableDatabase Placeables => placeables;
        public string PlainWallId => plainWallId;
        public RectInt Area => area;
        public int ModuleCells => Mathf.Max(1, moduleCells);
        public float RoomPartRefund => roomPartRefund;
        public float ItemRefund => itemRefund;
        public StartingLayoutData StartingLayout => startingLayout;
    }
}
