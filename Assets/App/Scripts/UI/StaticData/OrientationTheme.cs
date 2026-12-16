using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.StaticData
{
    [Serializable]
    public sealed class OrientationTheme
    {
        [SerializeField] private ThemeStyleSheet _themeStyleSheet;
        [SerializeField] private Vector2Int _referenceResolution = new(1080, 1920);
        [SerializeField, Range(0f, 1f)] private float _match = 1f;

        public ThemeStyleSheet ThemeStyleSheet => _themeStyleSheet;
        public Vector2Int ReferenceResolution => _referenceResolution;
        public float Match => _match;
    }
}
