using System;
using System.Collections.Generic;
using System.Threading;
using App.Scripts.Core.Common;
using App.Scripts.Core.Constants;
using App.Scripts.Engine.Addressable;
using App.Scripts.UI.Constants;
using App.Scripts.UI.Factory;
using App.Scripts.UI.StaticData;
using App.Scripts.UI.Toolkit.Base;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Services.UIService
{
    public sealed class UIService : IUIService, IDisposable
    {
        private const string POPUP_OVERLAY_VISIBLE_CLASS = "popup-overlay--visible";
        private const string POPUP_OVERLAY_CLOSED_CLASS = "popup-overlay--closed";

        private readonly IAddressableService _addressableService;
        private readonly IUIViewFactory _uiViewFactory;

        private UIAssetsConfig _assetsConfig;
        private VisualElement _screensContainer;
        private VisualElement _popupsContainer;
        private VisualElement _popupOverlay;

        private readonly Dictionary<Type, UIScreen> _screens = new();
        private readonly Dictionary<Type, UIPopup> _popups = new();
        private readonly List<UIPopup> _openPopups = new();

        private UIScreen _currentScreen;
        private bool _isShowingScreen;
        private bool _isShowingPopup;
        private int _overlayGeneration;

        public PanelRenderer PanelRenderer { get; }
        public ThemeSettings ThemeSettings { get; private set; }
        public VisualElement Root { get; private set; }

        public UIService(PanelRenderer panelRenderer, IAddressableService addressableService, IUIViewFactory uiViewFactory)
        {
            PanelRenderer = panelRenderer;
            _addressableService = addressableService;
            _uiViewFactory = uiViewFactory;
        }

        public async UniTask InitializeAsync(CancellationToken ct)
        {
            _assetsConfig = await _addressableService.Load<UIAssetsConfig>(AddressableConstants.UI_ASSETS_CONFIG, ct);

            ThemeSettings = _assetsConfig.ThemeSettings;

            VisualTreeAsset mainLayoutAsset = await _addressableService.Load<VisualTreeAsset>(_assetsConfig.MainLayout, ct);

            Root = await GetRootAsync(ct);
            mainLayoutAsset.CloneTree(Root);

            _screensContainer = Root.Q<VisualElement>(UxmlContainerNames.SCREENS_CONTENT);
            _popupsContainer = Root.Q<VisualElement>(UxmlContainerNames.POPUPS_CONTENT);
            _popupOverlay = Root.Q<VisualElement>(UxmlContainerNames.POPUP_OVERLAY);
            _popupOverlay.RegisterCallback<ClickEvent>(OnOverlayClicked);
        }

        private UniTask<VisualElement> GetRootAsync(CancellationToken ct)
        {
            UniTaskCompletionSource<VisualElement> tcs = new();

            void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
            {
                renderer.UnregisterUIReloadCallback(OnUIReload);
                tcs.TrySetResult(root);
            }

            PanelRenderer.RegisterUIReloadCallback(OnUIReload);
            return tcs.Task.AttachExternalCancellation(ct);
        }

        public async UniTask ShowScreenAsync<TScreen>(CancellationToken ct = default) where TScreen : UIScreen
        {
            if (_isShowingScreen)
            {
                Log.Warning($"ShowScreenAsync<{typeof(TScreen).Name}> ignored — another screen transition is in progress");
                return;
            }

            _isShowingScreen = true;
            try
            {
                Type screenType = typeof(TScreen);

                if (!_screens.TryGetValue(screenType, out UIScreen screen))
                {
                    screen = await LoadAsync<TScreen>(_screensContainer, ct);
                    _screens[screenType] = screen;
                }

                if (_currentScreen == screen)
                    return;

                _currentScreen?.Hide();
                screen.Show();
                _currentScreen = screen;
            }
            finally
            {
                _isShowingScreen = false;
            }
        }

        public async UniTask ShowPopupAsync<TPopup>(CancellationToken ct = default) where TPopup : UIPopup
        {
            if (_isShowingPopup)
            {
                Log.Warning($"ShowPopupAsync<{typeof(TPopup).Name}> ignored — another popup transition is in progress");
                return;
            }

            _isShowingPopup = true;
            try
            {
                Type popupType = typeof(TPopup);

                if (!_popups.TryGetValue(popupType, out UIPopup popup))
                {
                    popup = await LoadAsync<TPopup>(_popupsContainer, ct);
                    _popups[popupType] = popup;
                }

                if (_openPopups.Contains(popup))
                    return;

                if (popup.ShowOverlay)
                    ShowOverlay();

                _openPopups.Add(popup);
                popup.Show();
            }
            finally
            {
                _isShowingPopup = false;
            }
        }

        public void ClosePopup<TPopup>() where TPopup : UIPopup
        {
            if (!_popups.TryGetValue(typeof(TPopup), out UIPopup popup) || !_openPopups.Remove(popup))
                return;

            popup.Hide();

            if (!_openPopups.Exists(open => open.ShowOverlay))
                HideOverlay();
        }

        private async UniTask<TView> LoadAsync<TView>(VisualElement container, CancellationToken ct) where TView : UIView
        {
            AssetReference assetReference = _assetsConfig.GetAsset<TView>();
            VisualTreeAsset visualTreeAsset = await _addressableService.Load<VisualTreeAsset>(assetReference, ct);

            visualTreeAsset.CloneTree(container, out int firstIndex, out _);

            return _uiViewFactory.Create<TView>(container[firstIndex]);
        }

        private void OnOverlayClicked(ClickEvent evt)
        {
            if (_openPopups.Count > 0)
                _openPopups[_openPopups.Count - 1].OnOverlayClicked();
        }

        private void ShowOverlay()
        {
            if (_popupOverlay.ClassListContains(POPUP_OVERLAY_VISIBLE_CLASS))
                return;

            int generation = ++_overlayGeneration;

            _popupOverlay.AddToClassList(POPUP_OVERLAY_CLOSED_CLASS);
            ViewTransition.AfterStateResolved(_popupOverlay, () => OpenOverlay(generation));
        }

        private void OpenOverlay(int generation)
        {
            if (generation != _overlayGeneration)
                return;

            _popupOverlay.RemoveFromClassList(POPUP_OVERLAY_CLOSED_CLASS);
            _popupOverlay.AddToClassList(POPUP_OVERLAY_VISIBLE_CLASS);
        }

        private void HideOverlay()
        {
            if (!_popupOverlay.ClassListContains(POPUP_OVERLAY_VISIBLE_CLASS))
                return;

            int generation = ++_overlayGeneration;

            _popupOverlay.RemoveFromClassList(POPUP_OVERLAY_VISIBLE_CLASS);
            _popupOverlay.AddToClassList(POPUP_OVERLAY_CLOSED_CLASS);
            ViewTransition.AfterTransition(_popupOverlay, () => CloseOverlay(generation));
        }

        private void CloseOverlay(int generation)
        {
            if (generation != _overlayGeneration)
                return;

            _popupOverlay.RemoveFromClassList(POPUP_OVERLAY_CLOSED_CLASS);
        }

        public void Dispose()
        {
            _popupOverlay?.UnregisterCallback<ClickEvent>(OnOverlayClicked);

            foreach (UIScreen screen in _screens.Values)
                screen.Dispose();

            foreach (UIPopup popup in _popups.Values)
                popup.Dispose();

            _screens.Clear();
            _popups.Clear();
            _openPopups.Clear();
        }
    }
}
