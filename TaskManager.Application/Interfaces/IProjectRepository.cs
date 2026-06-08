using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IProjectRepository : IRepository
{
    IEnumerable<Project> GetProjects();
    Project? GetSingleProject(int projectId);
}