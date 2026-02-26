using System.ComponentModel;
using Microsoft.SemanticKernel;
using TodoAiAgent.Models;

namespace TodoAiAgent.Plugins;

public class TodoPlugin
{
    private readonly List<TodoItem> _todos = [];
    private int _nextId = 1;

    [KernelFunction("add_task")]
    [Description("Add a new task to the todo list.")]
    public string AddTask([Description("The title of the task to add")] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "Task title cannot be empty.";

        var item = new TodoItem
        {
            Id = _nextId++,
            Title = title.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _todos.Add(item);
        return $"Task added: [{item.Id}] {item.Title}";
    }

    [KernelFunction("list_tasks")]
    [Description("List all tasks in the todo list.")]
    public string ListTasks()
    {
        if (_todos.Count == 0)
            return "Your todo list is empty.";

        var lines = _todos.Select(t =>
            $"[{t.Id}] {(t.IsCompleted ? "✓" : "○")} {t.Title}");

        return string.Join(Environment.NewLine, lines);
    }

    [KernelFunction("complete_task")]
    [Description("Mark a task as completed by its ID.")]
    public string CompleteTask([Description("The ID of the task to mark as completed")] int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item is null)
            return $"No task found with ID {id}.";

        if (item.IsCompleted)
            return $"Task [{id}] '{item.Title}' is already completed.";

        item.IsCompleted = true;
        return $"Task [{id}] '{item.Title}' marked as completed.";
    }

    [KernelFunction("remove_task")]
    [Description("Remove a task from the todo list by its ID.")]
    public string RemoveTask([Description("The ID of the task to remove")] int id)
    {
        var item = _todos.FirstOrDefault(t => t.Id == id);
        if (item is null)
            return $"No task found with ID {id}.";

        _todos.Remove(item);
        return $"Task [{id}] '{item.Title}' removed.";
    }
}
