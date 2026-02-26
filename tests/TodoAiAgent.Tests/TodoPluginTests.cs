using TodoAiAgent.Plugins;

namespace TodoAiAgent.Tests;

public class TodoPluginTests
{
    private readonly TodoPlugin _plugin = new();

    [Fact]
    public void AddTask_WithValidTitle_ReturnsConfirmationWithId()
    {
        var result = _plugin.AddTask("Buy groceries");

        Assert.Contains("[1]", result);
        Assert.Contains("Buy groceries", result);
    }

    [Fact]
    public void AddTask_WithEmptyTitle_ReturnsErrorMessage()
    {
        var result = _plugin.AddTask("   ");

        Assert.Contains("empty", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddTask_MultipleItems_AssignsIncrementingIds()
    {
        _plugin.AddTask("First task");
        _plugin.AddTask("Second task");
        var result = _plugin.AddTask("Third task");

        Assert.Contains("[3]", result);
    }

    [Fact]
    public void ListTasks_WhenEmpty_ReturnsEmptyMessage()
    {
        var result = _plugin.ListTasks();

        Assert.Contains("empty", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ListTasks_WithTasks_ShowsAllTasks()
    {
        _plugin.AddTask("First task");
        _plugin.AddTask("Second task");

        var result = _plugin.ListTasks();

        Assert.Contains("First task", result);
        Assert.Contains("Second task", result);
    }

    [Fact]
    public void ListTasks_ShowsCompletionStatus()
    {
        _plugin.AddTask("Pending task");
        _plugin.AddTask("Done task");
        _plugin.CompleteTask(2);

        var result = _plugin.ListTasks();

        Assert.Contains("○", result);
        Assert.Contains("✓", result);
    }

    [Fact]
    public void CompleteTask_WithValidId_MarksAsCompleted()
    {
        _plugin.AddTask("Write report");

        var result = _plugin.CompleteTask(1);

        Assert.Contains("[1]", result);
        Assert.Contains("completed", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CompleteTask_WithInvalidId_ReturnsNotFoundMessage()
    {
        var result = _plugin.CompleteTask(99);

        Assert.Contains("99", result);
        Assert.Contains("No task found", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CompleteTask_AlreadyCompleted_ReturnsAlreadyCompletedMessage()
    {
        _plugin.AddTask("Task");
        _plugin.CompleteTask(1);

        var result = _plugin.CompleteTask(1);

        Assert.Contains("already completed", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RemoveTask_WithValidId_RemovesTask()
    {
        _plugin.AddTask("To be deleted");

        var result = _plugin.RemoveTask(1);

        Assert.Contains("[1]", result);
        Assert.Contains("removed", result, StringComparison.OrdinalIgnoreCase);

        var list = _plugin.ListTasks();
        Assert.Contains("empty", list, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RemoveTask_WithInvalidId_ReturnsNotFoundMessage()
    {
        var result = _plugin.RemoveTask(42);

        Assert.Contains("42", result);
        Assert.Contains("No task found", result, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddTask_TrimsTitleWhitespace()
    {
        var result = _plugin.AddTask("  Trimmed title  ");

        Assert.Contains("Trimmed title", result);
        Assert.DoesNotContain("  Trimmed title  ", result);
    }
}
