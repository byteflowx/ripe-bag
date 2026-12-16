using App.Scripts.Core.Enums;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Services.Loader
{
    public interface ILoaderService
    {
        void Initialize(VisualElement loaderContainer);

        void Show(LoaderMoment moment);
        void Hide();
    }
}
