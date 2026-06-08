using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskRepository : IRepository
{
    IEnumerable<TaskInfo> GetTasks();
    TaskInfo? GetSingleTask(int taskId);
}