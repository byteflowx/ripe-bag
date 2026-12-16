using App.Scripts.AppFlow;
using App.Scripts.UI.Toolkit.Base;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Popups
{
    public sealed class BootstrapErrorPopup : UIPopup
    {
        private readonly IAppFlowService _appFlow;

        public BootstrapErrorPopup(IAppFlowService appFlow)
        {
            _appFlow = appFlow;
        }

        public override void OnOverlayClicked()
        {
            _appFlow.Restart();
        }

        protected override void SetVisualElements()
        {
        }

        protected override void RegisterCallbacks()
        {
            Events.RegisterCallback<ClickEvent>(Root, OnClicked);
        }

        private void OnClicked(ClickEvent evt)
        {
            _appFlow.Restart();
        }
    }
}
