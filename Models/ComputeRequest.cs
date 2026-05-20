using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudScheduler.Models
{
    public class ComputeRequest
    {
        public string ClientId { get; }
        public string ResourceType { get; }
        public int BasePriority { get; }
        public int CurrentPriority { get; set; }
        public DateTime EntryTime { get; }

        public ComputeRequest(string clientId, string resourceType, int basePriority)
        {
            ClientId = clientId;
            ResourceType = resourceType.ToUpper();
            BasePriority = basePriority;
            CurrentPriority = basePriority;
            EntryTime = Services.SimulationClock.Now;
        }

        public bool HasAged => CurrentPriority > BasePriority;

        public double WaitingSeconds =>
            (Services.SimulationClock.Now - EntryTime).TotalSeconds;
    }
}
