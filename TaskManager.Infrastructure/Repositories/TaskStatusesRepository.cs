using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface ITaskStatusRepository
    {
        IEnumerable<TasksStatus> GetTaskStatuses();
        TasksStatus? GetSingleTaskStatus(int taskStatusId);
    }

    public class TaskStatusesRepository : ITaskStatusRepository
    {
        private readonly DataContextEF _context;

        public TaskStatusesRepository(DataContextEF context)
        {
            _context = context;
        }

        public IEnumerable<TasksStatus> GetTaskStatuses()
        {
            return _context.TaskStatus.ToList();
        }
        public TasksStatus? GetSingleTaskStatus(int taskStatusId)
        {
            return _context.TaskStatus.FirstOrDefault(s => s.TaskStatusId == taskStatusId);
        }

    }
}