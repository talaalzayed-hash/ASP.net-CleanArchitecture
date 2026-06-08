using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskStatusRepository : IRepository
{
    IEnumerable<TasksStatus> GetTaskStatuses();
    TasksStatus? GetSingleTaskStatus(int taskStatusId);
}