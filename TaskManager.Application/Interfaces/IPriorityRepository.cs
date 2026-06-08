
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IPriorityRepository : IRepository
{
    IEnumerable<Priority> GetPriorities();
    Priority? GetSinglePriority(int priorityId);
}