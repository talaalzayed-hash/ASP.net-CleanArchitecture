using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly DataContextEF _context;

        public ActivityLogRepository(DataContextEF context)
        {
            _context = context;
        }
        public IEnumerable<ActivityLog> GetLogsByTask(int taskId)
        {
            return _context.ActivityLogs
                .Where(a => a.TaskId == taskId)
                .ToList();
        }
    }
}