
using TaskManagerConsoleApp.Task_Service;
TaskService taskService = new TaskService();

bool isRunning = true;
while (isRunning)
{
    Console.WriteLine("//////////////////////////////////////////////////////");
    Console.WriteLine("welcome in Task program...");
    Console.WriteLine("enter your choice you want");
    Console.WriteLine($"1-Add Task \n" +
                       "2-Show All Tasks \n" +
                       "3-Filter Tasks by Status \n" +
                       "4-Update Task Status \n" +
                       "5-Delete task from List\n" +
                        "0-Exit" );
 
    string? choice = Console.ReadLine();
    Console.Clear();

    switch (choice)
    {
        case "1":
            taskService.AddTask();
            break;
        case "2":
            taskService.ShowAllTasks();
            break;
        case "3":
            taskService.FilterByStatus();
            break;
        case "4":
            taskService.UpdateTask();
            break;
        case "5":
            taskService.DeleteTask();
            break;
        case "0":
            isRunning = false;
            break;
        default:
            Console.WriteLine("invalid choice!...");
            break;

    }

}





public enum TaskStatus
{
    Pending,
    InProgress,
    Completed
}
 public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public TaskStatus Status { get; set; }
}
