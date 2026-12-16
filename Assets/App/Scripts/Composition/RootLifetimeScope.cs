using System;
using App.Scripts.AppFlow;
using App.Scripts.Composition.Bootstrap;
using App.Scripts.Composition.Flow;
using App.Scripts.Composition.StateMachine;
using App.Scripts.Composition.StateMachine.States;
using App.Scripts.Domain.Collection;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Onboarding;
using App.Scripts.Domain.Progress;
using App.Scripts.Domain.Runs;
using App.Scripts.Domain.Settings;
using App.Scripts.Engine.Addressable;
using App.Scripts.Engine.Audio;
using App.Scripts.Engine.Effects;
using App.Scripts.Engine.LocalStorage;
using App.Scripts.Engine.Localization;
using App.Scripts.Engine.SceneLoader;
using App.Scripts.Engine.Time;
using App.Scripts.UI.Factory;
using App.Scripts.UI.Orientation;
using App.Scripts.UI.Services.Loader;
using App.Scripts.UI.Services.Theme;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Base;
using App.Scripts.UI.Toolkit.Popups;
using App.Scripts.UI.Toolkit.Screens;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace App.Scripts.Composition
{
    public sealed class RootLifetimeScope : LifetimeScope
    {
        [SerializeField] private PanelRenderer _panelRenderer;
        [SerializeField] private LayoutOrientationComponent _layoutOrientation;
        [SerializeField] private AudioComponent _audio;
        [SerializeField] private ConfettiComponent _confetti;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_panelRenderer);
            builder.RegisterComponent(_layoutOrientation);
            builder.RegisterComponent(_audio);
            builder.RegisterComponent(_confetti);

            RegisterEngine(builder);
            RegisterDomain(builder);
            RegisterUi(builder);
            RegisterAppFlow(builder);

            builder.RegisterEntryPoint<AppBootstrap>();
        }

        private static void RegisterEngine(IContainerBuilder builder)
        {
            builder.Register<AddressableService>(Lifetime.Singleton).As<IAddressableService>();
            builder.Register<UnityTimeService>(Lifetime.Singleton).As<IUnityTimeService>();
            builder.Register<AudioService>(Lifetime.Singleton).As<IAudioService>();
            builder.Register<ConfettiService>(Lifetime.Singleton).As<IConfettiService>();
            builder.Register<LocalStorageService>(Lifetime.Singleton).As<ILocalStorageService>();
            builder.Register<SceneLoaderService>(Lifetime.Singleton).As<ISceneLoaderService>();
            builder.Register<LocalizationService>(Lifetime.Singleton).As<ILocalizationService>();
        }

        private static void RegisterDomain(IContainerBuilder builder)
        {
            builder.Register<SettingsService>(Lifetime.Singleton).As<ISettingsService>();
            builder.Register<OnboardingService>(Lifetime.Singleton).As<IOnboardingService>();
            builder.Register<GameContentService>(Lifetime.Singleton).As<IGameContentService>();
            builder.Register<CollectionService>(Lifetime.Singleton).As<ICollectionService>();
            builder.Register<ProgressService>(Lifetime.Singleton).As<IProgressService>();
            builder.Register<RunService>(Lifetime.Singleton).As<IRunService>();
        }

        private static void RegisterUi(IContainerBuilder builder)
        {
            builder.RegisterFactory<Type, UIView>(
                container => type => (UIView)container.Resolve(type),
                Lifetime.Singleton);

            builder.Register<UIViewFactory>(Lifetime.Singleton).As<IUIViewFactory>();
            builder.Register<LoaderService>(Lifetime.Singleton).As<ILoaderService>();
            builder.Register<UIService>(Lifetime.Singleton).As<IUIService>();
            builder.Register<ThemeService>(Lifetime.Singleton).As<IThemeService>();

            builder.Register<GameScreen>(Lifetime.Transient);
            builder.Register<CollectionPopup>(Lifetime.Transient);
            builder.Register<GameOverPopup>(Lifetime.Transient);
            builder.Register<BootstrapErrorPopup>(Lifetime.Transient);
        }

        private static void RegisterAppFlow(IContainerBuilder builder)
        {
            builder.Register<AppStateMachine>(Lifetime.Singleton).AsSelf();
            builder.Register<AppFlowService>(Lifetime.Singleton).As<IAppFlowService>().AsSelf();

            builder.Register<CreateUiState>(Lifetime.Singleton).As<IState>();
            builder.Register<LoadLocalSaveState>(Lifetime.Singleton).As<IState>();
            builder.Register<FromBootToGameState>(Lifetime.Singleton).As<IState>();
            builder.Register<GameState>(Lifetime.Singleton).As<IState>();
        }
    }
}
