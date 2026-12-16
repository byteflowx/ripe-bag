using System;
using App.Scripts.Core.Enums;
using App.Scripts.UI.Orientation;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.StaticData;
using R3;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Services.Theme
{
    public sealed class ThemeService : IThemeService, IDisposable
    {
        private const string CLASS_PORTRAIT = "orientation-portrait";
        private const string CLASS_LANDSCAPE = "orientation-landscape";

        private readonly IUIService _uiService;
        private readonly LayoutOrientationComponent _orientation;
        private DisposableBag _disposables;

        public ThemeService(IUIService uiService, LayoutOrientationComponent orientation)
        {
            _uiService = uiService;
            _orientation = orientation;
        }

        public void Initialize()
        {
            _orientation.CurrentOrientation
                .Subscribe(ApplyTheme)
                .AddTo(ref _disposables);
        }

        private void ApplyTheme(LayoutOrientation orientation)
        {
            VisualElement root = _uiService.Root;

            if (root == null)
                return;

            bool isPortrait = orientation == LayoutOrientation.Portrait;
            root.EnableInClassList(CLASS_PORTRAIT, isPortrait);
            root.EnableInClassList(CLASS_LANDSCAPE, !isPortrait);

            ThemeSettings settings = _uiService.ThemeSettings;
            OrientationTheme target = settings.Resolve(orientation);
            OrientationTheme other = settings.Resolve(isPortrait ? LayoutOrientation.Landscape : LayoutOrientation.Portrait);

            VisualElement styleTarget = root.panel == null ? root : root.panel.visualTree;
            SwapThemeStyleSheet(styleTarget, other.ThemeStyleSheet, target.ThemeStyleSheet);

            PanelSettings panelSettings = _uiService.PanelRenderer.panelSettings;

            if (panelSettings == null)
                return;

            panelSettings.referenceResolution = target.ReferenceResolution;
            panelSettings.match = target.Match;
        }

        private static void SwapThemeStyleSheet(VisualElement root, ThemeStyleSheet toRemove, ThemeStyleSheet toAdd)
        {
            if (toRemove != null && root.styleSheets.Contains(toRemove))
                root.styleSheets.Remove(toRemove);

            if (toAdd != null && !root.styleSheets.Contains(toAdd))
                root.styleSheets.Add(toAdd);
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }
    }
}
