// Structs for the Avatars system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Avatars
    // One catalog entry: which sheet a species + class combination uses. Empty species or class = any.
    [Serializable]
    public struct AvatarSheetEntry
    {
        [Tooltip("Empty = any species.")]
        [SerializeField] private SpeciesData species;
        [Tooltip("Empty = any class.")]
        [SerializeField] private ClassData classData;
        [SerializeField] private AdventurerSpriteSheet sheet;

        public SpeciesData Species => species;
        public ClassData Class => classData;
        public AdventurerSpriteSheet Sheet => sheet;

        // −1 if it doesn't apply to this combination; otherwise 2 = exact, 1 = one side matched, 0 = matches anyone.
        public int Specificity(SpeciesData forSpecies, ClassData forClass)
        {
            if (sheet == null)
                return -1;
            if (species != null && species != forSpecies)
                return -1;
            if (classData != null && classData != forClass)
                return -1;
            return (species ? 1 : 0) + (classData ? 1 : 0);
        }
    }
    
    // One frame of the walk bob: lift and sway sideways (sheet pixels), lean (degrees, + = toward the sway side).
    // NOTE: default = standing still.
    public readonly struct AvatarBobPose
    {
        public int LiftPixels { get; }
        public int SwayPixels { get; }
        public float LeanDegrees { get; }

        public AvatarBobPose(int liftPixels, int swayPixels, float leanDegrees)
        {
            LiftPixels = liftPixels;
            SwayPixels = swayPixels;
            LeanDegrees = leanDegrees;
        }
    }
    
    // One avatar as the sidestep solver sees it this frame: its path position, where it's heading, and whether it's walking.
    public readonly struct SidestepAgent
    {
        public AdventurerAvatar Avatar { get; }
        public Vector3 Position { get; }   // NOTE: The PATH position (not the drawn one).
        public Vector3 Direction { get; }  // NOTE: Normalized, flat (XZ); zero = standing still.

        public SidestepAgent(AdventurerAvatar avatar, Vector3 position, Vector3 direction)
        {
            Avatar = avatar;
            Position = position;
            Direction = direction;
        }

        public bool IsWalking => Direction.sqrMagnitude > 0.0001f;

        // The walker's right, flat (Unity is left-handed: forward +Z → right +X).
        public Vector3 Right => new(Direction.z, 0f, -Direction.x);
    }
    #endregion
}
