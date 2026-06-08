using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IProjectMemberRepository : IRepository
{
    IEnumerable<ProjectMember> GetProjectMembers();
    ProjectMember? GetSingleProjectMember(int projectMemberId);
}