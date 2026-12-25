// A choice on the card drawn as a visible dropdown (CardPopupLook) that keeps the card's text layout: the box is exactly as wide as
// its label and the arrow hangs in the space after it.
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardDropdown
    {
        private readonly CardPopupLook _look;

        public CardDropdown(float fontSize, CardScaler scaler)
        {
            Field = new DropdownField();
            _look = new CardPopupLook(Field, fontSize, scaler, () => Field.value);
            Field.RegisterValueChangedCallback(_ => _look.Refit());
        }

        public DropdownField Field { get; }

        // The box that shows the tints.
        public VisualElement Input => _look.Input;

        public void SetChoices(List<string> choices) => Field.choices = choices;

        // Shows a value without raising a change (binding a draft) and resizes to it.
        public void SetValue(string value)
        {
            if (Field.value != value)
                Field.SetValueWithoutNotify(value);
            _look.Refit();
        }
    }
}