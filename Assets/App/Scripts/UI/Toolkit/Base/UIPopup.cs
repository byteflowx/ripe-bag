namespace App.Scripts.UI.Toolkit.Base
{
    public abstract class UIPopup : UIView
    {
        private const string VISIBLE_CLASS = "popup--visible";
        private const string HIDDEN_CLASS = "popup--hidden";
        private const string CLOSING_CLASS = "popup--closing";
        private const string POP_CLASS = "popup--pop";

        protected override string VisibleClass => VISIBLE_CLASS;
        protected override string HiddenClass => HIDDEN_CLASS;
        protected override string AnimationClass => POP_CLASS;
        protected override string ClosingClass => AnimationClass == null ? null : CLOSING_CLASS;

        public virtual bool ShowOverlay => true;

        public virtual void OnOverlayClicked()
        {
        }

        public override void Show()
        {
            Root.BringToFront();
            base.Show();
        }
    }
}
