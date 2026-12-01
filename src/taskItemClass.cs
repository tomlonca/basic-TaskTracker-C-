namespace Tasktracker;

public class TaskItem : TaskTracker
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
