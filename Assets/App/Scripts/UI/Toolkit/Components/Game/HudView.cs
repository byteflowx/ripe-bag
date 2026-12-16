using System.Collections.Generic;
using App.Scripts.Domain.Runs;
using App.Scripts.UI.Constants;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class HudView
    {
        private const string STAR_CLASS = "goal__star";
        private const string STAR_LABEL_CLASS = "goal__star-label";
        private const float FULL_PERCENT = 100f;

        private readonly Label _coins;
        private readonly VisualElement _soundIcon;
        private readonly List<VisualElement> _stars = new();
        private IReadOnlyList<int> _thresholds;

        public VisualElement CoinIcon { get; }
        public VisualElement Coins => _coins;
        public VisualElement Goal { get; }
        public VisualElement GoalFill { get; }

        public HudView(VisualElement root)
        {
            CoinIcon = root.Q<VisualElement>(UxmlGameNames.COIN_ICON);
            _coins = root.Q<Label>(UxmlGameNames.COIN_VALUE);
            Goal = root.Q<VisualElement>(UxmlGameNames.GOAL_BAR);
            GoalFill = root.Q<VisualElement>(UxmlGameNames.GOAL_FILL);
            _soundIcon = root.Q<VisualElement>(UxmlGameNames.SOUND_ICON);
        }

        public void BuildGoal(RunRules rules)
        {
            _thresholds = rules.StarThresholds;

            foreach (int threshold in _thresholds)
            {
                VisualElement star = GameElementFactory.Icon(IconClasses.STAR_OFF, STAR_CLASS);
                star.style.left = Length.Percent(FULL_PERCENT * threshold / rules.TopStarThreshold);
                star.Add(GameElementFactory.Text(threshold.ToString(), STAR_LABEL_CLASS));
                Goal.Add(star);
                _stars.Add(star);
            }
        }

        public void Render(int coins, bool soundOn)
        {
            _coins.text = coins.ToString();

            for (int i = 0; i < _stars.Count; i++)
            {
                bool earned = coins >= _thresholds[i];
                _stars[i].EnableInClassList(IconClasses.STAR_ON, earned);
                _stars[i].EnableInClassList(IconClasses.STAR_OFF, !earned);
            }

            _soundIcon.EnableInClassList(IconClasses.SOUND_ON, soundOn);
            _soundIcon.EnableInClassList(IconClasses.SOUND_OFF, !soundOn);
        }
    }
}
