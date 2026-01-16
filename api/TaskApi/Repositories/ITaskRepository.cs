using TaskApi.Models;

namespace TaskApi.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(Guid id);
    TaskItem Create(TaskItem task);
    TaskItem? Update(TaskItem task);
    bool Delete(Guid id);
}
