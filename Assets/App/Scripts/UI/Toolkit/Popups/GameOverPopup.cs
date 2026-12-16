using App.Scripts.Core.Constants;
using App.Scripts.Domain.Onboarding;
using App.Scripts.Domain.Runs;
using App.Scripts.Engine.Effects;
using App.Scripts.Engine.Localization;
using App.Scripts.UI.Constants;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Base;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Popups
{
    public sealed class GameOverPopup : UIPopup
    {
        private readonly IRunService _runs;
        private readonly IOnboardingService _onboarding;
        private readonly ILocalizationService _localization;
        private readonly IUIService _ui;
        private readonly IConfettiService _confetti;

        private VisualElement _confettiView;

        public GameOverPopup(IRunService runs, IOnboardingService onboarding, ILocalizationService localization, IUIService ui, IConfettiService confetti)
        {
            _runs = runs;
            _onboarding = onboarding;
            _localization = localization;
            _ui = ui;
            _confetti = confetti;
        }

        protected override void SetVisualElements()
        {
            _confettiView = Root.Q<VisualElement>(UxmlGameOverNames.CONFETTI);
            Root.Q<Label>(UxmlGameOverNames.TITLE).text = _localization.GetString(LocalizationKeys.GAME_OVER);
            Root.Q<Label>(UxmlGameOverNames.RESTART_LABEL).text = _localization.GetString(LocalizationKeys.RESTART);
        }

        protected override void RegisterCallbacks()
        {
            Root.Q<VisualElement>(UxmlGameOverNames.RESTART_BUTTON).AddManipulator(new Clickable(Restart));
        }

        protected override void OnShow()
        {
            _confettiView.style.backgroundImage = Background.FromRenderTexture(_confetti.Play());
        }

        protected override void OnHide()
        {
            _confetti.Stop();
        }

        private void Restart()
        {
            _ui.ClosePopup<GameOverPopup>();
            _runs.StartNew(!_onboarding.IsTutorialDone);
        }
    }
}
