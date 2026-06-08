using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<TaskInfo> GetTasks();
        TaskInfo? GetSingleTask(int taskId);
        IEnumerable<TaskInfo> GetTasksByProject(int projectId);
        IEnumerable<TaskInfo> GetTasksByUser(int userId);
    }

    public class TaskRepository : ITaskRepository
    {
        private readonly DataContextEF _context;

        public TaskRepository(DataContextEF context)
        {
            _context = context;
        }

        public IEnumerable<TaskInfo> GetTasks()
        {
            return _context.TaskInfo.ToList();
        }

        public TaskInfo? GetSingleTask(int taskId)
        {
            return _context.TaskInfo.FirstOrDefault(t => t.TaskId == taskId);
        }

        public IEnumerable<TaskInfo> GetTasksByProject(int projectId)
        {
            return _context.TaskInfo
                .Where(t => t.ProjectId == projectId)
                .ToList();
        }

        public IEnumerable<TaskInfo> GetTasksByUser(int userId)
        {
            return _context.TaskInfo
                .Where(t => t.AssignedToUserId == userId)
                .ToList();
        }
    }
}