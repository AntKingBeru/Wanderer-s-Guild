// Config section for Build: its values are the BuildToolSettings asset in Data/Config/Build, edited in the Game Config window.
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
    public class BuildToolSettings : ConfigSection
    {
        [Tooltip("Id of the room part the Door tool places.")]
        [SerializeField] private string doorPartId = "part_door";

        [Tooltip("Transparent unlit material for the ghosts (URP Unlit, Surface Transparent) — tinted per use.")]
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Color validColor = new(0.4f, 1f, 0.45f, 0.45f);
        [SerializeField] private Color invalidColor = new(1f, 0.35f, 0.3f, 0.45f);
        [Tooltip("The part the Remove tool would take away.")]
        [SerializeField] private Color removeColor = new(1f, 0.65f, 0.2f, 0.55f);

        [Tooltip("World height of the floor the pointer is projected onto.")]
        [SerializeField] private float floorHeight;
        [Tooltip("Cursor label offset from the pointer (UI pixels).")]
        [SerializeField] private Vector2 cursorLabelOffset = new(6f, -6f);
        [Tooltip("Remove: how close to a part the pointer must be (modules; 0.3 ≈ 1.2 cells).")]
        [SerializeField, Range(0.05f, 0.5f)] private float removePickDistance = 0.3f;

        [Tooltip("Build mode's tint over the guild door's kept-clear lane.")]
        [SerializeField] private Color doorLaneColor = new(1f, 0.3f, 0.25f, 0.18f);

        public string DoorPartId => doorPartId;
        public Material GhostMaterial => ghostMaterial;
        public Color ValidColor => validColor;
        public Color InvalidColor => invalidColor;
        public Color RemoveColor => removeColor;
        public float FloorHeight => floorHeight;
        public Vector2 CursorLabelOffset => cursorLabelOffset;
        public float RemovePickDistance => removePickDistance;
        public Color DoorLaneColor => doorLaneColor;
    }
}
