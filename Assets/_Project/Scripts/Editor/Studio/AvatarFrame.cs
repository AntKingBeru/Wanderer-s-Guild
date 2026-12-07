// The avatar frame size for editor tools: GameConfig prefab › Avatars › Frame Size, or the fallback when there's no prefab.
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class AvatarFrame
    {
        private static Vector2Int? _size;

        // NOTE: Read once per script reload — a changed Frame Size shows after the next reload.
        public static Vector2Int Size => _size ??= Read();

        private static Vector2Int Read()
        {
            var config = GameConfigPrefab.Find();
            return config ? config.Avatars.FrameSize : DataStudioConfig.FallbackFrameSize;
        }
    }
}