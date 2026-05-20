using CloudScheduler.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudScheduler.Services
{
    public class PriorityScheduler
    {
        private readonly List<ComputeRequest> _queue;
        public int AgingThreshold { get; }

        public PriorityScheduler(int agingThreshold = 10)
        {
            AgingThreshold = agingThreshold;
            _queue = new List<ComputeRequest>();
        }

        public int Count => _queue.Count;

        public void AddRequest(ComputeRequest request)
        {
            _queue.Add(request);

            Console.WriteLine(
                $"\nRequest added: {request.ClientId} | " +
                $"{request.ResourceType} | Priority {request.BasePriority}"
            );
        }

        public void ApplyAging()
        {
            foreach (var request in _queue)
            {
                int intervals =
                    (int)(request.WaitingSeconds / AgingThreshold);

                int newPriority =
                    Math.Min(10, request.BasePriority + intervals);

                request.CurrentPriority = newPriority;
            }

            Console.WriteLine("\nAging applied successfully.");
        }

        public void AllocateTop(int n)
        {
            if (_queue.Count == 0)
            {
                Console.WriteLine("\nQueue is empty.");
                return;
            }

            var sortedQueue = _queue
                .OrderByDescending(r => r.CurrentPriority)
                .ThenBy(r => r.EntryTime)
                .Take(n)
                .ToList();

            Console.WriteLine("\nAllocated Requests:");

            foreach (var request in sortedQueue)
            {
                Console.WriteLine(
                    $"{request.ClientId} | {request.ResourceType} | " +
                    $"Priority: {request.CurrentPriority}"
                );

                _queue.Remove(request);
            }
        }

        public void DisplayQueue()
        {
            if (_queue.Count == 0)
            {
                Console.WriteLine("\nQueue is empty.");
                return;
            }

            var sortedQueue = _queue
                .OrderByDescending(r => r.CurrentPriority)
                .ThenBy(r => r.EntryTime);

            Console.WriteLine("\nCurrent Queue:");

            foreach (var request in sortedQueue)
            {
                Console.WriteLine(
                    $"{request.ClientId} | {request.ResourceType} | " +
                    $"Base: {request.BasePriority} | " +
                    $"Current: {request.CurrentPriority}"
                );
            }
        }
    }
}
