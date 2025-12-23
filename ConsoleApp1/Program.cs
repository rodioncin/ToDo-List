using System;
using Rodon.Task;

internal class Program
{
    private static void Main(string[] args)
    {
        var taskBoard = new TaskBoard();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1 - Add a new task");
            Console.WriteLine("2 - Display tasks and quit");

            string? command = Console.ReadLine();

            switch (command)
            {
                case "1":
                    Console.Write("Enter task description: ");
                    string? description = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        taskBoard.Add(description);
                        Console.WriteLine("Task added.");
                    }
                    else
                    {
                        Console.WriteLine("Task description cannot be empty.");
                    }
                    break;

                case "2":
                    taskBoard.PrintTasks();
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid command. Type 1 or 2.");
                    break;
            }
        }
    }
}
