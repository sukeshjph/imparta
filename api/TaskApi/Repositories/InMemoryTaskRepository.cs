using TaskApi.Models;

namespace TaskApi.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _syncLock = new();

    public IEnumerable<TaskItem> GetAll()
    {
        lock (_syncLock)
        {
            return _tasks.OrderByDescending(t => t.CreatedAt).ToList();
        }
    }

    public TaskItem? GetById(Guid id)
    {
        lock (_syncLock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public TaskItem Create(TaskItem task)
    {
        lock (_syncLock)
        {
            task.Id = Guid.NewGuid();
            task.CreatedAt = DateTime.UtcNow;
            _tasks.Add(task);
            return task;
        }
    }

    public TaskItem? Update(TaskItem task)
    {
        lock (_syncLock)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == task.Id);
            if (existing == null) return null;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.Status = task.Status;
            return existing;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_syncLock)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            _tasks.Remove(task);
            return true;
        }
    }
}
