using System;
using App.Scripts.UI.Constants;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class TutorialView
    {
        private const string HIDDEN_CLASS = "tutorial--hidden";
        private const string BELOW_CLASS = "bubble--below";
        private const string ABOVE_CLASS = "bubble--above";
        private const string RIGHT_CLASS = "bubble--right";
        private const string LEFT_CLASS = "bubble--left";
        private const string ICON_VISIBLE_CLASS = "bubble__icon--visible";
        private const char LINE_BREAK = '\n';
        private const float BUBBLE_GAP = 46f;
        private const float EDGE = 20f;
        private const float TOP_EDGE = 40f;
        private const float KEEP_MARGIN = 34f;
        private const float ARROW_HALF_WIDTH = 28f;

        private readonly VisualElement _root;
        private readonly VisualElement _stage;
        private readonly GameEffects _effects;
        private readonly VisualElement _hole;
        private readonly VisualElement _pulse;
        private readonly VisualElement _bubble;
        private readonly VisualElement _arrow;
        private readonly VisualElement _icon;
        private readonly Label _firstLine;
        private readonly Label _rest;
        private readonly VisualElement _ok;
        private readonly VisualElement _skip;

        private Func<VisualElement> _target;
        private float _padding;
        private string _iconClass;
        private Rect _holeRect;
        private bool _isVisible;

        public TutorialView(VisualElement root, VisualElement stage, GameEffects effects)
        {
            _root = root.Q<VisualElement>(UxmlGameNames.TUTORIAL);
            _stage = stage;
            _effects = effects;
            _hole = root.Q<VisualElement>(UxmlGameNames.TUTORIAL_HOLE);
            _pulse = root.Q<VisualElement>(UxmlGameNames.TUTORIAL_PULSE);
            _bubble = root.Q<VisualElement>(UxmlGameNames.BUBBLE);
            _arrow = root.Q<VisualElement>(UxmlGameNames.BUBBLE_ARROW);
            _icon = root.Q<VisualElement>(UxmlGameNames.BUBBLE_ICON);
            _firstLine = root.Q<Label>(UxmlGameNames.BUBBLE_FIRST_LINE);
            _rest = root.Q<Label>(UxmlGameNames.BUBBLE_REST);
            _ok = root.Q<VisualElement>(UxmlGameNames.BUBBLE_OK);
            _skip = root.Q<VisualElement>(UxmlGameNames.BUBBLE_SKIP);
        }

        public VisualElement Bubble => _bubble;

        public void Show(string text, string iconClass, bool showOk, bool showSkip, Func<VisualElement> target, float padding)
        {
            string[] lines = text.Split(LINE_BREAK, 2);
            _firstLine.text = lines[0];
            _rest.text = lines.Length > 1 ? lines[1] : string.Empty;
            _rest.style.display = lines.Length > 1 ? DisplayStyle.Flex : DisplayStyle.None;

            if (_iconClass != null)
                _icon.RemoveFromClassList(_iconClass);

            _iconClass = iconClass;
            _icon.EnableInClassList(ICON_VISIBLE_CLASS, iconClass != null);

            if (iconClass != null)
                _icon.AddToClassList(iconClass);

            _ok.style.display = showOk ? DisplayStyle.Flex : DisplayStyle.None;
            _skip.style.display = showSkip ? DisplayStyle.Flex : DisplayStyle.None;
            _target = target;
            _padding = padding;

            if (!_isVisible)
            {
                _isVisible = true;
                _holeRect = default;
                _root.RemoveFromClassList(HIDDEN_CLASS);
                _effects.Pulse(_pulse);
            }

            _effects.PopIn(_bubble);
            Point();
        }

        public void Hide()
        {
            if (!_isVisible)
                return;

            _isVisible = false;
            _root.AddToClassList(HIDDEN_CLASS);
            _effects.Stop(_pulse);
        }

        public void Point()
        {
            VisualElement target = _isVisible ? _target() : null;
            Vector2 bubble = _bubble.layout.size;

            if (target == null || float.IsNaN(bubble.y))
                return;

            Rect bounds = _effects.BoundsOf(target);
            Rect hole = new(bounds.x - _padding, bounds.y - _padding, bounds.width + 2f * _padding, bounds.height + 2f * _padding);

            if (hole != _holeRect)
            {
                if (_holeRect.width > 0f)
                    _effects.Move(_hole, _holeRect, hole);

                _holeRect = hole;
                _hole.style.left = hole.x;
                _hole.style.top = hole.y;
                _hole.style.width = hole.width;
                _hole.style.height = hole.height;
            }

            Place(bounds, bubble);
        }

        private void Place(Rect target, Vector2 bubble)
        {
            Vector2 stage = _stage.layout.size;
            float gap = _padding + BUBBLE_GAP;
            bool below = target.yMax + gap + bubble.y < stage.y - EDGE;
            bool above = !below && target.y - gap - bubble.y > TOP_EDGE;
            bool right = !below && !above && target.xMax + gap + bubble.x < stage.x - EDGE;
            bool left = !below && !above && !right;

            float x = right ? target.xMax + gap : left ? target.x - gap - bubble.x : Keep(target.center.x - bubble.x / 2f, stage.x - bubble.x);
            float y = below ? target.yMax + gap : above ? target.y - gap - bubble.y : Keep(target.center.y - bubble.y / 2f, stage.y - bubble.y);

            _bubble.style.left = x;
            _bubble.style.top = y;
            _bubble.EnableInClassList(BELOW_CLASS, below);
            _bubble.EnableInClassList(ABOVE_CLASS, above);
            _bubble.EnableInClassList(RIGHT_CLASS, right);
            _bubble.EnableInClassList(LEFT_CLASS, left);
            _arrow.style.left = below || above ? new StyleLength(target.center.x - x - ARROW_HALF_WIDTH) : new StyleLength(StyleKeyword.Null);
        }

        private static float Keep(float value, float max) => Mathf.Max(KEEP_MARGIN, Mathf.Min(max - KEEP_MARGIN, value));
    }
}
