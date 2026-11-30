using System.Linq.Expressions;
using System.Runtime.InteropServices;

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
                    Console.WriteLine("");
                    Console.WriteLine("Thank you for using TaskTraker. Bye bye");
                    return;
                default:
                    break;
            }
        }
    }


    class TaskTracker
    {
        public List<TaskItem> tasksList;
        public TaskTracker()
        {
            this.tasksList = [];
        }

        public void clearTasks()
        {
            Console.WriteLine("Clearing all task items from list");
            this.tasksList = [];
        }

        public void listAllTasks()
        {
            Console.WriteLine("|    ID     |            created             |       name         |    description   |");
            Console.WriteLine("------------------------------------------------------------------------");
            foreach (TaskItem task in tasksList)
            {
                Console.WriteLine($"|    {task.id}   | {Convert.ToDateTime(task.creationTimestamp)} |    {task.name}|      {task.description}       |");
                Console.WriteLine("------------------------------------------------------------------------");
            }
        }

        public void addTask()
        {
            string name;
            string description;
            string id = "";
            string[] existingTaskIDs = getAllIds();
            
            Console.WriteLine("Name: ");
            name = Console.ReadLine() ?? "no-name";
            Console.WriteLine("Description: ");
            description = Console.ReadLine() ?? "";

            do {
                id = new Random().Next(1000, 9999).ToString();
            } while(existingTaskIDs.Contains(id));

            tasksList.Add(new TaskItem(name, description, id));
        }

        public bool removeTask()
        {
            string id;
            Console.WriteLine("ID of task to remove:");
            id = Console.ReadLine() ?? "";
            int n = tasksList.RemoveAll(task => task.id == id);
            if (n > 0)
            {
                Console.WriteLine("Task removed");
                return true;
            } else return false;
            
        }

        private string[] getAllIds()
        {
            return this.tasksList.Select(task => task.id).ToArray();
        }

    }


    class TaskItem : TaskTracker
    {
        public string name {get; set;} 
        public string id {get; set;}
        public string creationTimestamp {get; set;}
        public string description {get; set;}
        
        public TaskItem(string name, string description, string id)
        {
            this.name = name;
            this.description = description;
            this.id = id;
            this.creationTimestamp = DateTime.Now.ToString();
        }
    }
    
}

