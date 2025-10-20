using Wybod.TaskTest.Data.Models;

namespace Wybod.TaskTest.Data.Repositories;

public interface ITaskRepository
{
    IEnumerable<TaskItem> GetAll();
    TaskItem? GetById(Guid id);
    TaskItem Create(TaskItem task);
    bool Update(Guid id, TaskItem task);
    bool Delete(Guid id);
}

public class TaskRepository : ITaskRepository
{
    private readonly IDataContext _dataContext;

    public TaskRepository(IDataContext dataContext)
    {
        _dataContext = dataContext;
    }
    public IEnumerable<TaskItem> GetAll()
    {
        return _dataContext.Tasks;
    }

    public TaskItem? GetById(Guid id)
    {
        return _dataContext.Tasks.FirstOrDefault(t => t.Id == id);
    }

    public TaskItem Create(TaskItem task)
    {
        task.Id = Guid.NewGuid();
        task.CreatedAt = DateTime.UtcNow;
        _dataContext.Tasks.Add(task);
        return task;
    }

    public bool Update(Guid  id, TaskItem task)
    {
        var existing = _dataContext.Tasks.FirstOrDefault(t => t.Id == id);
        if (existing == null) return false;

        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.IsCompleted = task.IsCompleted;
        existing.CompletedAt = task.IsCompleted ? DateTime.UtcNow : null;
        return true;
    }

    public bool Delete(Guid id)
    {
        var task = _dataContext.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return false;

        _dataContext.Tasks.Remove(task);
        return true;
    }
}