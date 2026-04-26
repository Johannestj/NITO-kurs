using TaskManager.Models;
using TaskManager.Services;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager.Tests;

public class TaskServiceTests
{
    private static TaskService CreateService() =>
        new TaskService(new InMemoryTaskRepository());

    // --- Level 1: Basic add/remove ---

    [Fact]
    public async Task AddTask_WithValidTitle_AddsTask()
    {
        var service = CreateService();

        await service.AddTaskAsync("Buy milk", "");

        var tasks = await service.GetAllTasksAsync();
        Assert.Single(tasks);
        Assert.Equal("Buy milk", tasks[0].Title);
    }

    [Fact]
    public async Task AddTask_TrimsTitle()
    {
        var service = CreateService();

        await service.AddTaskAsync("  Buy milk  ", "");

        var tasks = await service.GetAllTasksAsync();
        Assert.Equal("Buy milk", tasks[0].Title);
    }

    [Fact]
    public async Task AddTask_WithEmptyTitle_ThrowsArgumentException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddTaskAsync("", ""));
    }

    [Fact]
    public async Task AddTask_WithWhitespaceTitle_ThrowsArgumentException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddTaskAsync("   ", ""));
    }

    [Fact]
    public async Task DeleteTask_RemovesTask()
    {
        var service = CreateService();
        await service.AddTaskAsync("To delete", "");
        var tasks = await service.GetAllTasksAsync();
        var taskId = tasks[0].Id;

        await service.DeleteTaskAsync(taskId);

        var remaining = await service.GetAllTasksAsync();
        Assert.Empty(remaining);
    }

    [Fact]
    public async Task DeleteTask_WithNonExistentId_DoesNotThrow()
    {
        var service = CreateService();

        var ex = await Record.ExceptionAsync(() => service.DeleteTaskAsync(Guid.NewGuid()));
        Assert.Null(ex);
    }

    [Fact]
    public async Task GetAllTasks_ReturnsAllTasks()
    {
        var service = CreateService();
        await service.AddTaskAsync("Task 1", "");
        await service.AddTaskAsync("Task 2", "");
        await service.AddTaskAsync("Task 3", "");

        var tasks = await service.GetAllTasksAsync();

        Assert.Equal(3, tasks.Count);
    }

    // --- Level 2: Categories and status ---

    [Fact]
    public async Task AddTask_WithCategoryAndStatus_SetsCorrectly()
    {
        var service = CreateService();

        await service.AddTaskAsync("Study Blazor", "Read docs", TaskCategory.Learning, TaskStatus.Doing);

        var tasks = await service.GetAllTasksAsync();
        Assert.Equal(TaskCategory.Learning, tasks[0].Category);
        Assert.Equal(TaskStatus.Doing, tasks[0].Status);
    }

    [Fact]
    public async Task UpdateStatus_ChangesStatus()
    {
        var service = CreateService();
        await service.AddTaskAsync("Task", "");
        var tasks = await service.GetAllTasksAsync();
        var id = tasks[0].Id;

        await service.UpdateStatusAsync(id, TaskStatus.Done);

        var updated = await service.GetAllTasksAsync();
        Assert.Equal(TaskStatus.Done, updated[0].Status);
    }

    [Fact]
    public async Task UpdateStatus_WithNonExistentId_DoesNotThrow()
    {
        var service = CreateService();

        var ex = await Record.ExceptionAsync(() => service.UpdateStatusAsync(Guid.NewGuid(), TaskStatus.Done));
        Assert.Null(ex);
    }

    [Fact]
    public async Task UpdateTask_UpdatesFields()
    {
        var service = CreateService();
        await service.AddTaskAsync("Old title", "Old desc");
        var tasks = await service.GetAllTasksAsync();
        var task = tasks[0];

        task.Title = "New title";
        task.Description = "New desc";
        task.Category = TaskCategory.Work;
        task.Status = TaskStatus.Doing;
        await service.UpdateTaskAsync(task);

        var updated = await service.GetAllTasksAsync();
        Assert.Equal("New title", updated[0].Title);
        Assert.Equal("New desc", updated[0].Description);
        Assert.Equal(TaskCategory.Work, updated[0].Category);
        Assert.Equal(TaskStatus.Doing, updated[0].Status);
    }

    // --- Level 3: Filtering ---

    [Fact]
    public async Task GetFilteredTasks_ByCategory_ReturnsOnlyMatchingCategory()
    {
        var service = CreateService();
        await service.AddTaskAsync("Work task", "", TaskCategory.Work, TaskStatus.Todo);
        await service.AddTaskAsync("Personal task", "", TaskCategory.Personal, TaskStatus.Todo);

        var workTasks = await service.GetFilteredTasksAsync(category: TaskCategory.Work);

        Assert.Single(workTasks);
        Assert.Equal("Work task", workTasks[0].Title);
    }

    [Fact]
    public async Task GetFilteredTasks_ByStatus_ReturnsOnlyMatchingStatus()
    {
        var service = CreateService();
        await service.AddTaskAsync("Todo task", "", TaskCategory.Other, TaskStatus.Todo);
        await service.AddTaskAsync("Done task", "", TaskCategory.Other, TaskStatus.Done);

        var doneTasks = await service.GetFilteredTasksAsync(status: TaskStatus.Done);

        Assert.Single(doneTasks);
        Assert.Equal("Done task", doneTasks[0].Title);
    }

    [Fact]
    public async Task GetFilteredTasks_BySearchText_IsCaseInsensitive()
    {
        var service = CreateService();
        await service.AddTaskAsync("Buy groceries", "milk and eggs");
        await service.AddTaskAsync("Read book", "chapter 5");

        var results = await service.GetFilteredTasksAsync(searchText: "MILK");

        Assert.Single(results);
        Assert.Equal("Buy groceries", results[0].Title);
    }

    [Fact]
    public async Task GetFilteredTasks_WithNullFilters_ReturnsAll()
    {
        var service = CreateService();
        await service.AddTaskAsync("Task 1", "");
        await service.AddTaskAsync("Task 2", "");

        var results = await service.GetFilteredTasksAsync();

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task GetFilteredTasks_SearchByTitle_ReturnsMatchingTasks()
    {
        var service = CreateService();
        await service.AddTaskAsync("Buy milk", "");
        await service.AddTaskAsync("Study C#", "");

        var results = await service.GetFilteredTasksAsync(searchText: "study");

        Assert.Single(results);
        Assert.Equal("Study C#", results[0].Title);
    }

    // --- Events ---

    [Fact]
    public async Task TasksChanged_IsRaisedOnAdd()
    {
        var service = CreateService();
        var raised = false;
        service.TasksChanged += () => raised = true;

        await service.AddTaskAsync("Task", "");

        Assert.True(raised);
    }

    [Fact]
    public async Task TasksChanged_IsRaisedOnDelete()
    {
        var service = CreateService();
        await service.AddTaskAsync("Task", "");
        var tasks = await service.GetAllTasksAsync();
        var raised = false;
        service.TasksChanged += () => raised = true;

        await service.DeleteTaskAsync(tasks[0].Id);

        Assert.True(raised);
    }

    [Fact]
    public async Task TasksChanged_IsRaisedOnStatusUpdate()
    {
        var service = CreateService();
        await service.AddTaskAsync("Task", "");
        var tasks = await service.GetAllTasksAsync();
        var raised = false;
        service.TasksChanged += () => raised = true;

        await service.UpdateStatusAsync(tasks[0].Id, TaskStatus.Done);

        Assert.True(raised);
    }
}
