using CloudScheduler.Services;
using CloudScheduler.UI;

namespace CloudScheduler
{
    class Program
    {
        static void Main(string[] args)
        {
            PriorityScheduler scheduler =
                new PriorityScheduler();

            MenuHandler menu =
                new MenuHandler(scheduler);

            menu.Start();
        }
    }
}