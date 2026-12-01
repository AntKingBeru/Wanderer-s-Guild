// Four whole numbers in a row (STR * AGI * INT * VIT) edited as one StatBlock, each kept within the studio's stat range.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StatBlockField
    {
        private static readonly string[] Names = { "STR", "AGI", "INT", "VIT" };

        private readonly IntegerField[] _fields = new IntegerField[4];

        public VisualElement Root { get; }

        public StatBlockField(string label, string tooltip, Action<StatBlock> onChanged)
        {
            var onChanged1 = onChanged;

            Root = new VisualElement
            {
                tooltip = tooltip,
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    marginTop = 1,
                    marginBottom = 1
                }
            };

            Label title = new(label)
            {
                style =
                {
                    marginLeft = 3,
                    minWidth = DataStudioConfig.FieldLabelWidth,
                    width = DataStudioConfig.FieldLabelWidth
                }
            };
            Root.Add(title);

            for (var i = 0; i < _fields.Length; i++)
            {
                IntegerField field = new(Names[i])
                {
                    style =
                    {
                        flexGrow = 1,
                        flexBasis = 0
                    }
                };
                field.labelElement.style.minWidth = DataStudioConfig.StatLabelWidth;
                field.labelElement.style.width = DataStudioConfig.StatLabelWidth;

                // NOTE: Out-of-range values are pulled back into MinStat…MaxStat as they're typed.
                field.RegisterValueChangedCallback(evt =>
                {
                    var clamped = Mathf.Clamp(evt.newValue, DataStudioConfig.MinStat, DataStudioConfig.MaxStat);
                    if (clamped != evt.newValue)
                        field.SetValueWithoutNotify(clamped);
                    onChanged1(Value);
                });

                _fields[i] = field;
                Root.Add(field);
            }
        }

        public StatBlock Value => new(_fields[0].value, _fields[1].value, _fields[2].value, _fields[3].value);

        public void SetValue(StatBlock stats)
        {
            Set(0, stats.Strength);
            Set(1, stats.Agility);
            Set(2, stats.Intellect);
            Set(3, stats.Vitality);
        }

        private void Set(int index, int value)
        {
            if (_fields[index].value != value)
                _fields[index].SetValueWithoutNotify(value);
        }
    }
}