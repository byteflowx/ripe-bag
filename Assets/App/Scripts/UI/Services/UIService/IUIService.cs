using System.Threading;
using App.Scripts.UI.StaticData;
using App.Scripts.UI.Toolkit.Base;
using Cysharp.Threading.Tasks;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Services.UIService
{
    public interface IUIService
    {
        PanelRenderer PanelRenderer { get; }
        ThemeSettings ThemeSettings { get; }
        VisualElement Root { get; }

        UniTask InitializeAsync(CancellationToken ct);

        UniTask ShowScreenAsync<TScreen>(CancellationToken ct = default) where TScreen : UIScreen;

        UniTask ShowPopupAsync<TPopup>(CancellationToken ct = default) where TPopup : UIPopup;
        void ClosePopup<TPopup>() where TPopup : UIPopup;
    }
}
