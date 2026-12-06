// Six whole numbers in a row (STR, AGI, VIT, INT, FAI, CHA) edited as one StatBlock, each kept within the studio's stat range.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StatBlockField
    {
        private readonly IntegerField[] _fields = new IntegerField[StatBlock.Count];

        public VisualElement Root { get; }

        public StatBlockField(string label, string tooltip, Action<StatBlock> onChanged)
        {
            Root = new VisualElement
            {
                tooltip = tooltip,
                style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, marginTop = 1, marginBottom = 1 }
            };

            Label title = new(label)
            {
                style = { marginLeft = 3, minWidth = DataStudioConfig.FieldLabelWidth, width = DataStudioConfig.FieldLabelWidth }
            };
            Root.Add(title);

            for (var i = 0; i < _fields.Length; i++)
            {
                IntegerField field = new(StatLabels.Short(StatBlock.Order[i])) { style = { flexGrow = 1, flexBasis = 0 } };
                field.labelElement.style.minWidth = DataStudioConfig.StatLabelWidth;
                field.labelElement.style.width = DataStudioConfig.StatLabelWidth;

                // NOTE: Out-of-range values are pulled back into MinStat…MaxStat as they're typed.
                field.RegisterValueChangedCallback(evt =>
                {
                    var clamped = Mathf.Clamp(evt.newValue, DataStudioConfig.MinStat, DataStudioConfig.MaxStat);
                    if (clamped != evt.newValue)
                        field.SetValueWithoutNotify(clamped);
                    onChanged(Value);
                });

                _fields[i] = field;
                Root.Add(field);
            }
        }

        // NOTE: Field "i" edits StatBlock.Order[i].
        public StatBlock Value
        {
            get
            {
                StatBlock stats = default;
                for (var i = 0; i < _fields.Length; i++)
                    stats = stats.With(StatBlock.Order[i], _fields[i].value);
                return stats;
            }
        }

        public void SetValue(StatBlock stats)
        {
            for (var i = 0; i < _fields.Length; i++)
            {
                var value = stats[StatBlock.Order[i]];
                if (_fields[i].value != value)
                    _fields[i].SetValueWithoutNotify(value);
            }
        }
    }
}