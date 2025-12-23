namespace Rodon.Task;

public sealed class TaskBoard
{
    public List<Task> Tasks { get; init; } = new();

    public void Add(string description)
    {
        Tasks.Add(new Task(
            Guid.NewGuid(),
            description,
            false
        ));
    }

    public void PrintTasks()
    {
        if (Tasks.Count == 0)
        {
            Console.WriteLine("\nNo tasks available.");
            return;
        }

        Console.WriteLine("\nTask List:");
        for (int i = 0; i < Tasks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Tasks[i].Description}");
        }
    }
}
