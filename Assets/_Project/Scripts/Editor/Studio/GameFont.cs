// Finds the font the game's UI draws with — the font "PixelTheme.uss"'s text rule points to (one of its asset dependencies),
// else the font asset by name — so the studio's card measures text exactly as the game does.
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: The game's text font comes from the theme's ".unity-text-element { -unity-font-definition: url(...) }" rule, which
    // overrides the panel's text-settings default. Unity records that url() as a dependency of the .uss, so it's read from
    // there (public API only — the text settings' default font has no supported getter anymore).
    public static class GameFont
    {
        private static FontAsset _asset;
        private static bool _searched;

        // NOTE: Looked up once per domain; null → the editor font (the toolbar says so, and the card won't measure like the game).
        public static FontAsset Asset
        {
            get
            {
                if (_searched)
                    return _asset;

                _searched = true;
                _asset = FromTheme() ?? ByName();
                if (!_asset)
                    Debug.LogWarning($"[Requests Studio] Neither ''{RequestStudioConfig.GameThemeName}.uss'''s font nor a font asset named " +
                                     $"'{RequestStudioConfig.GameFontAssetName}' was found — the preview uses the editor font.");
                return _asset;
            }
        }

        // The first font asset the theme stylesheet references.
        private static FontAsset FromTheme()
        {
            var name = RequestStudioConfig.GameThemeName;
            foreach (var guid in AssetDatabase.FindAssets($"{name} t:StyleSheet"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) != name)
                    continue;

                foreach (var dependency in AssetDatabase.GetDependencies(path, false))
                {
                    if (AssetDatabase.GetMainAssetTypeAtPath(dependency) != typeof(FontAsset))
                        continue;

                    var font = AssetDatabase.LoadAssetAtPath<FontAsset>(dependency);
                    if (!font)
                        continue;
                    
                    return font;
                }
            }
            return null;
        }

        private static FontAsset ByName()
        {
            var name = RequestStudioConfig.GameFontAssetName;
            return AssetDatabase.FindAssets($"{name} t:FontAsset").Select(guid =>
                AssetDatabase.LoadAssetAtPath<FontAsset>(AssetDatabase.GUIDToAssetPath(guid))).FirstOrDefault(font => font && font.name == name);
        }
    }
}