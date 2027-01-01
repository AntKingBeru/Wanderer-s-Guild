// Structs for the Scene Management system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Scene Management
    // Maps a logical SceneId to the scene name listed in the Build Profile.
    [Serializable]
    public struct SceneEntry
    {
        [SerializeField] private SceneId id;
        [SerializeField] private string sceneName;

        public SceneEntry(SceneId id, string sceneName)
        {
            this.id = id;
            this.sceneName = sceneName;
        }
        
        public SceneId Id => id;
        public string SceneName => sceneName;
    }
    #endregion
}
