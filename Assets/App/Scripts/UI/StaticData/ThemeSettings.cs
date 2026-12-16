using App.Scripts.Core.Enums;
using UnityEngine;

namespace App.Scripts.UI.StaticData
{
    [CreateAssetMenu(fileName = "ThemeSettings", menuName = "App/Theme Settings")]
    public sealed class ThemeSettings : ScriptableObject
    {
        [SerializeField] private OrientationTheme _portrait;
        [SerializeField] private OrientationTheme _landscape;

        public OrientationTheme Resolve(LayoutOrientation orientation)
        {
            return orientation == LayoutOrientation.Portrait ? _portrait : _landscape;
        }
    }
}
