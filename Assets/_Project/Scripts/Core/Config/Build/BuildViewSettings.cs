// Config section for Build: its values are the BuildViewSettings asset in Data/Config/Build, edited in the Game Config window.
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
    public class BuildViewSettings : ConfigSection
    {
        [Tooltip("One floor tile per room module (4×4 cells), pivot at its centre. Empty = a generated placeholder.")]
        [SerializeField] private GameObject floorPrefab;
        [Tooltip("One pillar wherever walls of both axes meet (corners, T-junctions), pivot at its bottom centre. Empty = a placeholder.")]
        [SerializeField] private GameObject pillarPrefab;
        [Tooltip("Placeholders' material (walls, doors, floors, pillars without a prefab). Empty = Unity's default.")]
        [SerializeField] private Material placeholderMaterial;
        [Tooltip("Height of the wall models (placeholders use it too).")]
        [SerializeField, Min(0.1f)] private float wallHeight = 4f;
        [Tooltip("Thickness of the wall models (placeholders only).")]
        [SerializeField, Min(0.05f)] private float wallThickness = 0.375f;

        [Header("Cutaway")]
        [Tooltip("How walls between the camera and a room get out of the way. Needs the room-part cutaway material (setup).")]
        [SerializeField] private WallCutawayMode cutawayMode = WallCutawayMode.Lower;
        [Tooltip("Lower: how much of a cut wall stays standing (world units).")]
        [SerializeField, Min(0f)] private float stubHeight = 0.75f;
        [Tooltip("Fade: share of a cut wall's pixels dropped (dithered).")]
        [SerializeField, Range(0f, 1f)] private float fadeAmount = 0.75f;
        [Tooltip("Walls nearly parallel to the view (|cos| below this) are never cut — stops flicker while rotating.")]
        [SerializeField, Range(0f, 0.9f)] private float facingThreshold = 0.2f;
        [Tooltip("Shader property (world height above which a wall is clipped).")]
        [SerializeField] private string cutHeightProperty = "_CutHeight";
        [Tooltip("Shader property (0–1 share of pixels dithered away).")]
        [SerializeField] private string fadeProperty = "_Fade";

        [Header("Camera")]
        [Tooltip("Extra space (units) around the building for the camera's bounds.")]
        [SerializeField, Min(0f)] private float cameraBoundsPadding = 2f;

        public GameObject FloorPrefab => floorPrefab;
        public GameObject PillarPrefab => pillarPrefab;
        public Material PlaceholderMaterial => placeholderMaterial;
        public float WallHeight => wallHeight;
        public float WallThickness => wallThickness;
        public WallCutawayMode CutawayMode => cutawayMode;
        public float StubHeight => stubHeight;
        public float FadeAmount => fadeAmount;
        public float FacingThreshold => facingThreshold;
        public string CutHeightProperty => string.IsNullOrEmpty(cutHeightProperty) ? "_CutHeight" : cutHeightProperty;
        public string FadeProperty => string.IsNullOrEmpty(fadeProperty) ? "_Fade" : fadeProperty;
        public float CameraBoundsPadding => cameraBoundsPadding;
    }
}
