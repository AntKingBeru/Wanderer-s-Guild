// Config section for Scene Management: its values are the SceneSettings asset in Data/Config/App, edited in the Game Config window.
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
    public class SceneSettings : ConfigSection
    {
        [Tooltip("Scene the bootstrapper hands off to once booting finishes.")]
        [SerializeField] private SceneId firstSceneAfterBoot = SceneId.MainMenu;

        [SerializeField] private SceneEntry[] entries =
        {
            new(SceneId.Bootstrap, "Bootstrap"),
            new(SceneId.MainMenu, "MainMenu"),
            new(SceneId.Intro, "Intro"),
            new(SceneId.Game, "Game")
        };

        public SceneId FirstSceneAfterBoot => firstSceneAfterBoot;

        //Returns the Build Profile scene name for an id, or null when it isn't mapped.
        public string GetSceneName(SceneId id)
        {
            return (from entry in entries where entry.Id == id select entry.SceneName).FirstOrDefault();
        }
    }
}
