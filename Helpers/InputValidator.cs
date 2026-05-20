using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudScheduler.Helpers
{
    public static class InputValidator
    {
        public static bool IsValidResourceType(string type)
        {
            return type == "CPU" || type == "GPU";
        }

        public static bool IsValidPriority(int priority)
        {
            return priority >= 1 && priority <= 10;
        }
    }
}
