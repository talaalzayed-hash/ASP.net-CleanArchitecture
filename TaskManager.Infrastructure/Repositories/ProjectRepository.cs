using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface IProjectRepository
    {
        Project? GetSingleProject(int projectId);
        IEnumerable<Project> GetProjectsByUser(int userId);
    }

    public class ProjectRepository : IProjectRepository
    {
        private readonly DataContextEF _context;

        public ProjectRepository(DataContextEF context)
        {
            _context = context;
        }
        public Project? GetSingleProject(int projectId)
        {
            return _context.Projects.FirstOrDefault(p => p.ProjectId == projectId);
        }

        public IEnumerable<Project> GetProjectsByUser(int userId)
        {
            return _context.Projects
                .Where(p => p.CreatedByUserId == userId)
                .ToList();
        }
    }
}