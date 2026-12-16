using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class ArmedButton
    {
        private const string ARMED_CLASS = "btn--armed";
        private const long DISARM_DELAY_MS = 3000;

        private readonly VisualElement _button;
        private IVisualElementScheduledItem _disarm;

        public ArmedButton(VisualElement button)
        {
            _button = button;
        }

        public bool Confirm(bool withoutArming)
        {
            if (withoutArming || _button.ClassListContains(ARMED_CLASS))
            {
                Disarm();
                return true;
            }

            _button.AddToClassList(ARMED_CLASS);
            _disarm?.Pause();
            _disarm = _button.schedule.Execute(Disarm).StartingIn(DISARM_DELAY_MS);

            return false;
        }

        public void Disarm()
        {
            _disarm?.Pause();
            _disarm = null;
            _button.RemoveFromClassList(ARMED_CLASS);
        }
    }
}
