using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudScheduler.Services
{
    public static class SimulationClock
    {
        private static DateTime _currentTime =
            new DateTime(2025, 1, 1, 0, 0, 0);

        public static DateTime Now => _currentTime;

        public static void Advance(int seconds)
        {
            _currentTime = _currentTime.AddSeconds(seconds);
        }
    }
}
