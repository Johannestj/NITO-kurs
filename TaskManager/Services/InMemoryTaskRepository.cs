using TaskManager.Models;

namespace TaskManager.Services;

/// <summary>
/// Level 1 &amp; 2: In-memory task storage.
/// Level 3: Replace with LocalStorageTaskRepository for browser persistence.
/// Level 4: Replace with ApiTaskRepository for a real backend.
/// </summary>
public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public Task<IReadOnlyList<TaskItem>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<TaskItem>>(_tasks.AsReadOnly());

    public Task<TaskItem?> GetByIdAsync(Guid id)
        => Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));

    public Task AddAsync(TaskItem task)
    {
        _tasks.Add(task);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskItem task)
    {
        var index = _tasks.FindIndex(t => t.Id == task.Id);
        if (index >= 0)
            _tasks[index] = task;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        _tasks.RemoveAll(t => t.Id == id);
        return Task.CompletedTask;
    }
}
