using App.Scripts.Core.Constants;
using App.Scripts.Core.Enums;
using R3;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Orientation
{
    public sealed class LayoutOrientationComponent : MonoBehaviour
    {
        [SerializeField] private PanelRenderer _panelRenderer;

        private VisualElement _root;
        private Vector2 _lastResolution;
        private readonly ReactiveProperty<LayoutOrientation> _currentOrientation = new(LayoutOrientation.Portrait);
        public ReadOnlyReactiveProperty<LayoutOrientation> CurrentOrientation => _currentOrientation;

        
        private void OnEnable()
        {
            if (_panelRenderer == null)
                return;

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            if (_panelRenderer != null)
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);

            _root?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _root = null;
        }

        private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            _root?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);

            _root = root;
            _root.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            UpdateFromScreenSize();
        }

        private void OnDestroy()
        {
            _currentOrientation.Dispose();
        }

        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            UpdateFromScreenSize();
        }

        private void UpdateFromScreenSize()
        {
            Vector2 screenSize = new(Screen.width, Screen.height);

            if (screenSize.x <= 0 || screenSize.y <= 0)
                return;

            if (_lastResolution == screenSize)
                return;

            _lastResolution = screenSize;
            _currentOrientation.Value = CalculateOrientation(screenSize);
        }

        private static LayoutOrientation CalculateOrientation(Vector2 resolution)
        {
            if (resolution.y <= 0)
                return LayoutOrientation.Portrait;

            float aspectRatio = resolution.x / resolution.y;
            return aspectRatio >= LayoutConstants.LANDSCAPE_ASPECT_THRESHOLD ? LayoutOrientation.Landscape : LayoutOrientation.Portrait;
        }
    }
}
