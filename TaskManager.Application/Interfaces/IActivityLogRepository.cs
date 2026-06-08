using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IActivityLogRepository : IRepository
{
    IEnumerable<ActivityLog> GetActivityLogs();
    ActivityLog? GetSingleActivityLog(int activityLogId);
}