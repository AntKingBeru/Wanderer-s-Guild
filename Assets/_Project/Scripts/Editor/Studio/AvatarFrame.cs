// The avatar frame size for editor tools: Avatar Settings › Frame Size from the config asset, or the fallback without one.
using UnityEngine;
using WanderersGuild.EditorTools.ConfigTools;

namespace WanderersGuild.EditorTools.Studio
{
    public static class AvatarFrame
    {
        // NOTE: Read on every use (a dictionary lookup), so a changed Frame Size shows at once.
        public static Vector2Int Size =>
            EditorConfig.TryGet(out AvatarSettings avatars) ? avatars.FrameSize : DataStudioConfig.FallbackFrameSize;
    }
}