using CloudScheduler.Helpers;
using CloudScheduler.Models;
using CloudScheduler.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloudScheduler.UI
{
    public class MenuHandler
    {
        private readonly PriorityScheduler _scheduler;

        public MenuHandler(PriorityScheduler scheduler)
        {
            _scheduler = scheduler;
        }

        public void Start()
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SubmitRequest();
                        break;

                    case "2":
                        SimulateTime();
                        break;

                    case "3":
                        AllocateResources();
                        break;

                    case "4":
                        _scheduler.DisplayQueue();
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n1. Submit Request");
            Console.WriteLine("2. Simulate Time");
            Console.WriteLine("3. Allocate Resources");
            Console.WriteLine("4. Display Queue");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");
        }

        private void SubmitRequest()
        {
            Console.Write("Client ID: ");
            string id = Console.ReadLine();

            Console.Write("Resource Type (CPU/GPU): ");
            string type = Console.ReadLine().ToUpper();

            if (!InputValidator.IsValidResourceType(type))
            {
                Console.WriteLine("Invalid resource type.");
                return;
            }

            Console.Write("Priority (1-10): ");
            int priority = int.Parse(Console.ReadLine());

            if (!InputValidator.IsValidPriority(priority))
            {
                Console.WriteLine("Invalid priority.");
                return;
            }

            var request =
                new ComputeRequest(id, type, priority);

            _scheduler.AddRequest(request);
        }

        private void SimulateTime()
        {
            Console.Write("Enter seconds: ");
            int seconds = int.Parse(Console.ReadLine());

            SimulationClock.Advance(seconds);
            _scheduler.ApplyAging();

            Console.WriteLine(
                $"Time updated: {SimulationClock.Now:HH:mm:ss}"
            );
        }

        private void AllocateResources()
        {
            Console.Write("How many requests? ");
            int n = int.Parse(Console.ReadLine());

            _scheduler.AllocateTop(n);
        }
    }
}
