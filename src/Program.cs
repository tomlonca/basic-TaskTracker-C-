using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace Tasktracker;
class Programm {
    static void Main(string[] args)
    {
        TaskTracker taskTracker = new TaskTracker();
        while(true) {
            Console.WriteLine($"\n################# TaskTracker #################");
            Console.WriteLine("1. List task");
            Console.WriteLine("2. Add task");
            Console.WriteLine("3. remove task");
            Console.WriteLine("4. Clear tasks list");
            Console.WriteLine("5. Quit");
            string input = "";
            List<string> opitons = ["1","2","3","4","5"];
            while (opitons.Contains(input) == false)
            {
                Console.WriteLine("Please type the number of an action");
                input = Console.ReadLine() ?? "";
            }
            switch(input)
            {
                case "1":
                    taskTracker.listAllTasks();
                    break;
                case "2":
                    taskTracker.addTask();
                    break;
                case "3":
                    taskTracker.removeTask(); 
                    break;
                case "4":
                    taskTracker.clearTasks();
                    break;
                case "5":
                    Console.WriteLine("Thank you for using TaskTraker. Bye bye");
                    return;
                default:
                    break;
            }
        }
    }    
}

