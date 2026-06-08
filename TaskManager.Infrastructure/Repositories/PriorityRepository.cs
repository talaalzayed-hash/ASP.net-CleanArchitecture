using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface IPriorityRepository
    {
        IEnumerable<Priority> GetPriorities();
        Priority? GetSinglePriority(int priorityId);
    }
    public class PriorityRepository : IPriorityRepository
    {
        private readonly DataContextEF _context;

        public PriorityRepository(DataContextEF context)
        {
            _context = context;
        }
        public IEnumerable<Priority> GetPriorities()
        {
            return _context.Priorities.ToList();
        }
        public Priority? GetSinglePriority(int priorityId)
        {
            return _context.Priorities.FirstOrDefault(p => p.PriorityId == priorityId);
        }
    }
}