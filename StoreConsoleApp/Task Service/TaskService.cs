using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManagerConsoleApp.Task_Service
{
    internal class TaskService
    {
        List<TaskItem> tasks = new List<TaskItem>();
        int count = 0;

        public void AddTask()
        {
            Console.WriteLine("please enter title of Task you want....");
            string? userTitle = Console.ReadLine();

            Console.WriteLine("Please enter satus 1-Panding / 2-InProgress / 3-Completed  ");
            string? statusChoice = Console.ReadLine();

            TaskStatus userStatus = statusChoice
            switch
            {
                "1" => TaskStatus.Pending,
                "2" => TaskStatus.InProgress,
                "3" => TaskStatus.Completed,
                _ => TaskStatus.Pending
            };

            TaskItem userTask = new TaskItem();
            userTask.Id = ++count;
            userTask.Title = userTitle ?? "UnTitled";
            userTask.Status = userStatus;
            tasks.Add(userTask);
            Console.WriteLine("task added succefull...");

        }

        public void DeleteTask()
        {
            Console.WriteLine("All Tasks..");
            foreach (var item in tasks)
            {

                Console.WriteLine($"{item.Id}{item.Title}-{item.Status}");
            }
            Console.WriteLine("Check number of id you want to delete..");
            int numberId = 0;
            bool isConverted = int.TryParse(Console.ReadLine(), out numberId);
            if (isConverted)
            {
                var filterToDelete = tasks.FirstOrDefault(t => t.Id == numberId);
                if (filterToDelete != null)
                {
                    tasks.Remove(filterToDelete);
                    Console.WriteLine("task delete succesfull......");
                }
                else
                {
                    Console.WriteLine("Invalid Id....");
                }

            }
            else
            {

            }
        }

        public void UpdateTask()
        {
            Console.WriteLine("All Tasks..");
            foreach (var item in tasks)
            {

                Console.WriteLine($"{item.Id}{item.Title}-{item.Status}");
            }
            
            Console.WriteLine("please enter id you want to update...");
            int numberId = 0;
            bool isConverted = int.TryParse(Console.ReadLine(), out numberId);
            if (isConverted)
            {
                var taskUpdate = tasks.FirstOrDefault(t => t.Id == numberId);
                if (taskUpdate != null)
                {
                    Console.WriteLine("choose new status 1-Panding / 2-InProgress / 3-Completed ");
                    string? newUserChoice = Console.ReadLine();
                    TaskStatus newStatus = newUserChoice switch
                    {
                        "1" => TaskStatus.Pending,
                        "2" => TaskStatus.InProgress,
                        "3" => TaskStatus.Completed,
                        _ => taskUpdate.Status

                    };
                    taskUpdate.Status = newStatus;
                    Console.WriteLine("task Updated succesfull....");
                }
                else
                {
                    Console.WriteLine("task not found..");
                }
            }
            else
            {
                Console.WriteLine("invalid id..........");
            }
        }

        public void FilterByStatus()
        {
            Console.WriteLine("please enter your Filter choise 1-Panding / 2-InProgress / 3-Completed");
            string? userChoice = Console.ReadLine();
            TaskStatus selectedStatus = userChoice switch
            {
                "1" => TaskStatus.Pending,
                "2" => TaskStatus.InProgress,
                "3" => TaskStatus.Completed,
                _ => TaskStatus.Pending
            };
            var filteredTasks = tasks.Where(t => t.Status == selectedStatus).ToList();
            Console.WriteLine($"tasks with status: {selectedStatus}");
            if (filteredTasks.Count == 0)
            {
                Console.WriteLine("No found!.....");
            }
            else
            {
                foreach (var item in filteredTasks)
                {
                    Console.WriteLine($"{item.Id}-{item.Title}-{item.Status}");
                }
            }
        }

        public void ShowAllTasks()
        {
            Console.WriteLine("All Tasks...");
            if (tasks.Count == 0)
            {
                Console.WriteLine("no tasks available....");
                return;
            }
            foreach (var item in tasks)
            {

                Console.WriteLine($"{item.Id}-{item.Title}-{item.Status}");
            }
        }
    }
}
