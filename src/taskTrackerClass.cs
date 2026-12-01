namespace Tasktracker;

public class TaskTracker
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
            Console.WriteLine("#####  Your tasks  #####");
            foreach (TaskItem task in tasksList)
            {
                Console.WriteLine($"   > ID: {task.id}");
                Console.WriteLine($"   > Name: {task.name}");
                Console.WriteLine($"   > Desripcion: {task.id}");
                Console.WriteLine($"   > Created: {Convert.ToDateTime(task.creationTimestamp)}");
                Console.WriteLine($"---------------------------");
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
