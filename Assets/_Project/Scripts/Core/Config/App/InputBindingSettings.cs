// Config section for Input: its values are the InputBindingSettings asset in Data/Config/App, edited in the Game Config window.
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
    // NOTE: Named InputBindingSettings to avoid clashing with UnityEngine.InputSystem.InputSettings.
    public class InputBindingSettings : ConfigSection
    {
        [Tooltip("Button — <Keyboard>/escape. Pressed: skips the studio splash. Held: skips cutscenes.")]
        [SerializeField] private InputActionReference skip;

        [Tooltip("Button — <Keyboard>/anyKey + <Mouse>/left, right, middle buttons. Dismisses the title screen, advances cutscenes.")]
        [SerializeField] private InputActionReference anyKey;

        [Tooltip("Value (Vector2) — <Pointer>/position. Feeds PointerTracker.")]
        [SerializeField] private InputActionReference point;

        [Tooltip("Button — <Keyboard>/space. Pauses, or resumes at the last speed.")]
        [SerializeField] private InputActionReference togglePause;

        [Tooltip("Button — <Keyboard>/1. Normal speed.")]
        [SerializeField] private InputActionReference speedNormal;

        [Tooltip("Button — <Keyboard>/2. Fast speed.")]
        [SerializeField] private InputActionReference speedFast;

        [Tooltip("Button — <Keyboard>/3. Very fast speed.")]
        [SerializeField] private InputActionReference speedVeryFast;

        [Tooltip("Button — <Keyboard>/escape (Game map). Opens the in-game pause menu.")]
        [SerializeField] private InputActionReference pauseMenu;

        [Tooltip("Value (Vector2) — WASD + arrow-key composites (Game map). Pans the guild camera.")]
        [SerializeField] private InputActionReference cameraMove;

        [Tooltip("Button — <Mouse>/middleButton (Game map). Held: drag-pans the guild camera (with Point).")]
        [SerializeField] private InputActionReference cameraDrag;

        [Tooltip("Value (Axis) — 1D composite: negative <Keyboard>/q, positive <Keyboard>/e (Game map). Rotates 90°.")]
        [SerializeField] private InputActionReference cameraRotate;

        [Tooltip("Value (Axis) — <Mouse>/scroll/y (Game map). Zooms the guild camera (sign only).")]
        [SerializeField] private InputActionReference cameraZoom;

        [Tooltip("Button — <Mouse>/leftButton (Game map). Clicks the hovered guild object (opens its screen).")]
        [SerializeField] private InputActionReference worldClick;

        [Tooltip("Button — <Keyboard>/b (Game map). Opens / closes build mode.")]
        [SerializeField] private InputActionReference buildMode;

        [Tooltip("Button — <Keyboard>/r (Game map). Rotates the build ghost 90°.")]
        [SerializeField] private InputActionReference buildRotate;

        [Tooltip("Button — <Mouse>/rightButton (Game map). Deselects the facility being placed.")]
        [SerializeField] private InputActionReference buildCancel;

        [Tooltip("Button — <Keyboard>/i (Game map). Build mode: opens / closes the item menu.")]
        [SerializeField] private InputActionReference buildItems;

        [Tooltip("Button — <Keyboard>/z (Game map). Build mode: picks the Wall tool (again: puts it down).")]
        [SerializeField] private InputActionReference buildToolWall;

        [Tooltip("Button — <Keyboard>/x (Game map). Build mode: picks the Door tool.")]
        [SerializeField] private InputActionReference buildToolDoor;

        [Tooltip("Button — <Keyboard>/g (Game map). Build mode: picks the Guild Door tool.")]
        [SerializeField] private InputActionReference buildToolGuildDoor;

        [Tooltip("Button — <Keyboard>/delete + <Keyboard>/backspace (Game map). Build mode: Remove mode.")]
        [SerializeField] private InputActionReference buildToolRemove;

        public InputActionReference Skip => skip;
        public InputActionReference AnyKey => anyKey;
        public InputActionReference Point => point;
        public InputActionReference TogglePause => togglePause;
        public InputActionReference SpeedNormal => speedNormal;
        public InputActionReference SpeedFast => speedFast;
        public InputActionReference SpeedVeryFast => speedVeryFast;
        public InputActionReference PauseMenu => pauseMenu;
        public InputActionReference CameraMove => cameraMove;
        public InputActionReference CameraDrag => cameraDrag;
        public InputActionReference CameraRotate => cameraRotate;
        public InputActionReference CameraZoom => cameraZoom;
        public InputActionReference WorldClick => worldClick;
        public InputActionReference BuildMode => buildMode;
        public InputActionReference BuildRotate => buildRotate;
        public InputActionReference BuildCancel => buildCancel;
        public InputActionReference BuildItems => buildItems;
        public InputActionReference BuildToolWall => buildToolWall;
        public InputActionReference BuildToolDoor => buildToolDoor;
        public InputActionReference BuildToolGuildDoor => buildToolGuildDoor;
        public InputActionReference BuildToolRemove => buildToolRemove;
    }
}
