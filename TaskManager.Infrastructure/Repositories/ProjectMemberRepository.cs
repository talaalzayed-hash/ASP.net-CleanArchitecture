using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface IProjectMemberRepository
    {
        IEnumerable<ProjectMember> GetMembers();
        IEnumerable<ProjectMember> GetMembersByProject(int projectId);
        ProjectMember? GetSingleProjectMember(int projectMemberId);
    }

    public class ProjectMemberRepository : IProjectMemberRepository
    {
        private readonly DataContextEF _context;

        public ProjectMemberRepository(DataContextEF context)
        {
            _context = context;
        }

        public IEnumerable<ProjectMember> GetMembers()
        {
            return _context.ProjectMembers.ToList();
        }

        public IEnumerable<ProjectMember> GetMembersByProject(int projectId)
        {
            return _context.ProjectMembers
                .Where(pm => pm.ProjectId == projectId)
                .ToList();
        }
        public ProjectMember? GetSingleProjectMember(int projectMemberId)
        {
            return _context.ProjectMembers
                .FirstOrDefault(pm => pm.ProjectMemberId == projectMemberId);
        }

    }
}