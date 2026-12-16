using System;
using System.Collections.Generic;
using App.Scripts.Core.Constants;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Items;
using App.Scripts.Domain.Onboarding;
using App.Scripts.Domain.Runs;
using App.Scripts.Domain.Settings;
using App.Scripts.Engine.Audio;
using App.Scripts.Engine.Localization;
using App.Scripts.UI.Constants;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Base;
using App.Scripts.UI.Toolkit.Components.Game;
using App.Scripts.UI.Toolkit.Popups;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Screens
{
    public sealed class GameScreen : UIScreen
    {
        private const string FAIR_CLASS = "game--fair";
        private const int FIRST_DAY = 1;
        private const float BUY_FLIGHT_SECONDS = 0.42f;
        private const long GAME_OVER_DELAY_MS = 900;

        private readonly IRunService _runs;
        private readonly IGameContentService _content;
        private readonly IOnboardingService _onboarding;
        private readonly ISettingsService _settings;
        private readonly IAudioService _audio;
        private readonly ILocalizationService _localization;
        private readonly IUIService _ui;

        private VisualElement _stage;
        private HudView _hud;
        private DayStripView _days;
        private BagView _bag;
        private StallView _stall;
        private GameEffects _effects;
        private TutorialView _tutorial;
        private TutorialGuide _guide;
        private ArmedButton _restart;
        private int _chartTop;

        public GameScreen(IRunService runs, IGameContentService content, IOnboardingService onboarding, ISettingsService settings, IAudioService audio, ILocalizationService localization, IUIService ui)
        {
            _runs = runs;
            _content = content;
            _onboarding = onboarding;
            _settings = settings;
            _audio = audio;
            _localization = localization;
            _ui = ui;
        }

        protected override void SetVisualElements()
        {
            _stage = Root.Q<VisualElement>(UxmlGameNames.STAGE);
            _hud = new HudView(Root);
            _days = new DayStripView(Root.Q<VisualElement>(UxmlGameNames.DAY_STRIP));
            _bag = new BagView(Root.Q<VisualElement>(UxmlGameNames.PACK), Root.Q<VisualElement>(UxmlGameNames.BAG_SLOTS));
            _stall = new StallView(Root.Q<VisualElement>(UxmlGameNames.STALL), Root.Q<VisualElement>(UxmlGameNames.STALL_AWNING), Root.Q<VisualElement>(UxmlGameNames.STALL_SHOP), _localization.GetString(LocalizationKeys.SKIP_DAY));
            _effects = new GameEffects(_stage, Root.Q<VisualElement>(UxmlGameNames.EFFECTS), Root.Q<VisualElement>(UxmlGameNames.NIGHT), Root.Q<VisualElement>(UxmlGameNames.DAY_PLUS));
            _tutorial = new TutorialView(Root, _stage, _effects);
            _guide = new TutorialGuide(_onboarding, _localization, _content.Catalog, _hud, _days, _bag, _stall, () => _runs.Current);
            _restart = new ArmedButton(Root.Q<VisualElement>(UxmlGameNames.AGAIN_BUTTON));
        }

        protected override void RegisterCallbacks()
        {
            _runs.Started.Subscribe(OnRunStarted).RegisterTo(LifetimeToken);
            Events.RegisterCallback<ClickEvent>(Root, OnClicked);
            Events.RegisterCallback<GeometryChangedEvent>(_stage, _tutorial.Point);
            Events.RegisterCallback<GeometryChangedEvent>(_tutorial.Bubble, _tutorial.Point);

            Bind(UxmlGameNames.BOOK_BUTTON, OpenCollection);
            Bind(UxmlGameNames.SOUND_BUTTON, ToggleSound);
            Bind(UxmlGameNames.AGAIN_BUTTON, Restart);
            Bind(UxmlGameNames.BUBBLE_SKIP, SkipTutorial);

            VisualElement ok = Root.Q<VisualElement>(UxmlGameNames.BUBBLE_OK);
            ok.AddManipulator(new Clickable(() => Dispatch(new GameAction(GameActionKind.Background), ok)));
        }

        protected override void OnInitialized()
        {
            RunRules rules = _content.Rules;

            _chartTop = _content.Catalog.HighestStageValue * rules.FairMultiplier;
            _days.Build(rules, _localization.GetString(LocalizationKeys.FAIR_DAY));
            _hud.BuildGoal(rules);
            Root.Q<Label>(UxmlGameNames.BUBBLE_OK_LABEL).text = _localization.GetString(LocalizationKeys.TIP_OK);
        }

        protected override void OnShow()
        {
            if (_runs.Current == null)
                _runs.StartNew(!_onboarding.IsTutorialDone);
        }

        public override void Dispose()
        {
            _effects?.Dispose();
            base.Dispose();
        }

        private void Bind(string name, Action action)
        {
            Root.Q<VisualElement>(name).AddManipulator(new Clickable(action));
        }

        private void OnClicked(ClickEvent evt)
        {
            for (VisualElement element = evt.target as VisualElement; element != null; element = element.parent)
            {
                if (element.ClassListContains(GameElementFactory.BUTTON_CLASS))
                    return;
            }

            Dispatch(new GameAction(GameActionKind.Background), null);
        }

        private void Dispatch(GameAction action, VisualElement source)
        {
            TipDefinition tip = _guide.Current;

            if (tip != null)
            {
                bool hit = action.IsEnabled && tip.Allows(action.Kind) && IsInside(source, tip.Target());

                if (!tip.RequiresAction || (tip.IsOptional && !hit))
                {
                    _audio.PlaySound(SoundKeys.TIP);
                    _guide.Advance();
                    ShowTip();
                    return;
                }

                if (!hit)
                    return;

                if (tip.IsOptional)
                    _guide.MarkShown(tip);
            }

            if (!action.IsEnabled)
                return;

            switch (action.Kind)
            {
                case GameActionKind.Buy:
                    Buy(action.Item);
                    break;
                case GameActionKind.Sell:
                    Sell(action.Uid, source);
                    break;
                case GameActionKind.Wait:
                    Wait(source);
                    break;
            }
        }

        private void Buy(ItemDefinition item)
        {
            Rect from = _effects.BoundsOf(_stall.PictureOf(item));

            if (!_runs.TryBuy(item, out DayReport report))
                return;

            _audio.PlaySound(SoundKeys.BUY);
            Moved(report);
            _stage.schedule.Execute(() => FlyToBag(item, from, report.BoughtUid));
        }

        private void FlyToBag(ItemDefinition item, Rect from, int uid)
        {
            if (_bag.PictureOf(uid) is VisualElement picture)
                _effects.FlyPicture(item.Stages[0].Icon, from, _effects.BoundsOf(picture), BUY_FLIGHT_SECONDS);
        }

        private void Sell(int uid, VisualElement source)
        {
            Rect from = _effects.BoundsOf(source);

            if (!_runs.TrySell(uid, out SaleReport report))
                return;

            if (report.Gain > 0)
            {
                _audio.PlaySound(SoundKeys.SELL);
                _effects.FlyCoins(from, report.Gain, _effects.BoundsOf(_hud.CoinIcon));
            }
            else
            {
                _audio.PlaySound(SoundKeys.THROW_AWAY);
            }

            Moved(report.Day);
            _effects.Pop(_hud.Coins);
        }

        private void Wait(VisualElement source)
        {
            Rect from = _effects.BoundsOf(source);

            if (!_runs.TryWait(out DayReport report))
                return;

            _audio.PlaySound(SoundKeys.WAIT);
            _effects.FlyCoins(from, _content.Rules.WaitPrice, _effects.BoundsOf(_hud.CoinIcon));
            Moved(report);
        }

        private void Moved(DayReport report)
        {
            List<int> turned = new();
            List<VectorImage> departed = new();
            bool grew = false;
            bool spoiled = false;

            foreach (AgingEvent change in report.Events)
            {
                if (change.Uid == report.BoughtUid || !change.ChangedStage)
                    continue;

                turned.Add(change.Uid);

                if (change.LeftBag)
                    departed.Add(change.Item.Stages[change.FromStage].Icon);

                if (change.ValueChange < 0)
                    spoiled = true;
                else
                    grew = true;
            }

            if (grew)
                _audio.PlaySound(SoundKeys.STAGE_UP);

            if (spoiled)
                _audio.PlaySound(SoundKeys.STAGE_DOWN);

            if (report.DayPassed && _runs.Current.IsFairToday && !_runs.Current.IsOver)
                _audio.PlaySound(SoundKeys.FAIR_DAY);

            _guide.OnMoved();
            Render(report.DayPassed, turned, departed);

            if (report.DayPassed)
                _stage.schedule.Execute(AnnounceDay);

            if (_runs.Current.IsOver)
                Finish();
        }

        private void Finish()
        {
            Run run = _runs.Current;

            _audio.PlaySound(SoundKeys.FINISH);

            if (run.ClosingGain > 0)
                _effects.FlyCoins(_effects.BoundsOf(_bag.Root), run.ClosingGain, _effects.BoundsOf(_hud.CoinIcon));

            _effects.Pop(_hud.Coins);
            _stage.schedule.Execute(() => _ui.ShowPopupAsync<GameOverPopup>(LifetimeToken).Forget()).StartingIn(GAME_OVER_DELAY_MS);
        }

        private void AnnounceDay()
        {
            _effects.DayPlus(_effects.BoundsOf(_days.Today).center.x);
            _effects.Night();
        }

        private void OnRunStarted(Run run)
        {
            _restart.Disarm();
            _guide.Begin(run.IsTutorial);
            Render(false, Array.Empty<int>(), Array.Empty<VectorImage>());
        }

        private void Render(bool dayPassed, IReadOnlyList<int> turned, IReadOnlyList<VectorImage> departed)
        {
            Run run = _runs.Current;

            Root.EnableInClassList(FAIR_CLASS, run.IsFairToday && !run.IsOver);
            _hud.Render(run.Coins, _settings.IsSoundOn.CurrentValue);
            _effects.Fill(_hud.GoalFill, (float)run.Coins / run.Rules.TopStarThreshold);
            _days.Render(run);
            _bag.Render(run, _chartTop, departed, Dispatch);
            _stall.Render(run, _chartTop, Dispatch);

            foreach (int uid in turned)
            {
                if (_bag.PictureOf(uid) is VisualElement picture)
                    _effects.Turn(picture, 0f);
            }

            foreach (VisualElement departure in _bag.Departures)
                _effects.Away(departure);

            if (dayPassed)
            {
                _effects.Hop(_days.Marker);

                foreach (VisualElement marker in _bag.TodayMarkers)
                    _effects.Hop(marker);
            }

            ShowTip();
        }

        private void ShowTip()
        {
            _guide.Refresh(_runs.Current);
            TipDefinition tip = _guide.Current;

            if (tip == null)
            {
                _tutorial.Hide();
                return;
            }

            _tutorial.Show(tip.Text(), tip.IconClass, !tip.RequiresAction, _guide.ShowsSkip, tip.Target, tip.Padding);
        }

        private void SkipTutorial()
        {
            _guide.Skip();
            ShowTip();
        }

        private void Restart()
        {
            if (_restart.Confirm(_runs.Current.Day == FIRST_DAY))
                _runs.StartNew(!_onboarding.IsTutorialDone);
        }

        private void ToggleSound()
        {
            _settings.SetSoundOn(!_settings.IsSoundOn.CurrentValue);
            _hud.Render(_runs.Current.Coins, _settings.IsSoundOn.CurrentValue);
        }

        private void OpenCollection()
        {
            _ui.ShowPopupAsync<CollectionPopup>(LifetimeToken).Forget();
        }

        private static bool IsInside(VisualElement element, VisualElement ancestor)
        {
            for (VisualElement current = element; current != null && ancestor != null; current = current.parent)
            {
                if (current == ancestor)
                    return true;
            }

            return false;
        }
    }
}
