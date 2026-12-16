using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Base
{
    public static class ViewTransition
    {
        private const float MILLISECONDS_IN_SECOND = 1000f;

        public static void AfterStateResolved(VisualElement element, Action action)
        {
            element.schedule.Execute(() => element.schedule.Execute(action));
        }

        public static void AfterTransition(VisualElement element, Action action)
        {
            element.schedule.Execute(() => element.schedule.Execute(action).StartingIn(Milliseconds(element)));
        }

        private static long Milliseconds(VisualElement element)
        {
            return (long)(Longest(element.resolvedStyle.transitionDuration) + Longest(element.resolvedStyle.transitionDelay));
        }

        private static float Longest(IEnumerable<TimeValue> values)
        {
            float longest = 0f;

            foreach (TimeValue time in values)
            {
                float milliseconds = time.unit == TimeUnit.Second ? time.value * MILLISECONDS_IN_SECOND : time.value;

                if (milliseconds > longest)
                    longest = milliseconds;
            }

            return longest;
        }
    }
}
