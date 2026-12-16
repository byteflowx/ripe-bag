using System;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public static class GameElementFactory
    {
        public const string BUTTON_CLASS = "btn";

        private const string BUTTON_ICON_CLASS = "btn__icon";
        private const string BUTTON_LABEL_CLASS = "btn__label";
        private const string BUTTON_LABEL_SPACED_CLASS = "btn__label--spaced";

        public static VisualElement Element(string className)
        {
            VisualElement element = new();
            element.AddToClassList(className);
            return element;
        }

        public static Label Text(string text, string className)
        {
            Label label = new(text);
            label.AddToClassList(className);
            return label;
        }

        public static VisualElement Icon(string iconClass, string className)
        {
            VisualElement icon = Element(className);
            icon.AddToClassList(IconClasses.ICON);
            icon.AddToClassList(iconClass);
            return icon;
        }

        public static VisualElement Picture(VectorImage image, string className)
        {
            VisualElement picture = Element(className);
            picture.style.backgroundImage = new StyleBackground(image);
            return picture;
        }

        public static VisualElement Button(string className, GameAction action, Action<GameAction, VisualElement> dispatch, string iconClass, string text)
        {
            VisualElement button = Element(BUTTON_CLASS);
            button.AddToClassList(className);
            button.AddManipulator(new Clickable(() => dispatch(action, button)));

            if (iconClass != null)
                button.Add(Icon(iconClass, BUTTON_ICON_CLASS));

            if (text == null)
                return button;

            Label label = Text(text, BUTTON_LABEL_CLASS);
            label.EnableInClassList(BUTTON_LABEL_SPACED_CLASS, iconClass != null);
            button.Add(label);

            return button;
        }
    }
}
