using TaskManager.Models;

namespace TaskManager.Services;

/// <summary>
/// Abstraction for task data access.
/// Level 4: Swap this implementation for an API-backed or database-backed repository.
/// </summary>
public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(Guid id);
}
