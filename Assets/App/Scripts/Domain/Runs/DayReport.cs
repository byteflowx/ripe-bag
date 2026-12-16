using System;
using System.Collections.Generic;

namespace App.Scripts.Domain.Runs
{
    public sealed class DayReport
    {
        public static readonly DayReport NoDayPassed = new(false, 0, Array.Empty<AgingEvent>());

        public bool DayPassed { get; }
        public int BoughtUid { get; }
        public IReadOnlyList<AgingEvent> Events { get; }

        public DayReport(bool dayPassed, int boughtUid, IReadOnlyList<AgingEvent> events)
        {
            DayPassed = dayPassed;
            BoughtUid = boughtUid;
            Events = events;
        }
    }
}
