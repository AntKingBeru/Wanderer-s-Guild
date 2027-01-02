// GameConfig's inspector: its one field (the Config Set) plus a button that opens the Game Config window.
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.ConfigTools
{
    [CustomEditor(typeof(GameConfig))]
    public sealed class GameConfigEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            root.Add(new Button(GameConfigWindow.Open) { text = "Open Game Config", style = { marginTop = 6, height = 24 } });
            return root;
        }
    }
}