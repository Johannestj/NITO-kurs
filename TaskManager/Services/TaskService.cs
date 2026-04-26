using TaskManager.Models;

namespace TaskManager.Services;

/// <summary>
/// TaskService coordinates task operations and notifies UI of changes.
/// It delegates persistence to ITaskRepository, keeping business logic separate.
/// </summary>
public class TaskService
{
    private readonly ITaskRepository _repository;

    public event Action? TasksChanged;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    // --- Level 1: Basic add/remove ---

    public async Task<IReadOnlyList<TaskItem>> GetAllTasksAsync()
        => await _repository.GetAllAsync();

    public async Task AddTaskAsync(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description.Trim()
        };
        await _repository.AddAsync(task);
        TasksChanged?.Invoke();
    }

    public async Task DeleteTaskAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
        TasksChanged?.Invoke();
    }

    // --- Level 2: Categories and status ---

    public async Task AddTaskAsync(string title, string description, TaskCategory category, Models.TaskStatus status)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty.", nameof(title));

        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description.Trim(),
            Category = category,
            Status = status
        };
        await _repository.AddAsync(task);
        TasksChanged?.Invoke();
    }

    public async Task UpdateStatusAsync(Guid id, Models.TaskStatus newStatus)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task is null) return;

        task.Status = newStatus;
        await _repository.UpdateAsync(task);
        TasksChanged?.Invoke();
    }

    public async Task UpdateTaskAsync(TaskItem updatedTask)
    {
        if (string.IsNullOrWhiteSpace(updatedTask.Title))
            throw new ArgumentException("Title cannot be empty.");

        await _repository.UpdateAsync(updatedTask);
        TasksChanged?.Invoke();
    }

    // --- Level 3: Filtering ---

    public async Task<IReadOnlyList<TaskItem>> GetFilteredTasksAsync(
        TaskCategory? category = null,
        Models.TaskStatus? status = null,
        string? searchText = null)
    {
        var all = await _repository.GetAllAsync();
        return all
            .Where(t => category is null || t.Category == category)
            .Where(t => status is null || t.Status == status)
            .Where(t => string.IsNullOrWhiteSpace(searchText)
                        || t.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                        || t.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(t => t.CreatedAt)
            .ToList()
            .AsReadOnly();
    }
}
