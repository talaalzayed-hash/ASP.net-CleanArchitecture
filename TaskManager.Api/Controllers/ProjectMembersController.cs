using AutoMapper;
using TaskManager.Domain;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectMemberEFController : ControllerBase
{
    private readonly IProjectMemberRepository _projectMemberRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;

    public ProjectMemberEFController(
        IProjectMemberRepository projectMemberRepository,
        IRepository repository,
        IMapper mapper)
    {
        _projectMemberRepository = projectMemberRepository;
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("GetMembersByProject/{projectId}")]
    public IEnumerable<ProjectMember> GetMembersByProject(int projectId)
    {
        return _projectMemberRepository.GetMembersByProject(projectId);
    }

    [HttpPost("AddProjectMember")]
    public ActionResult AddProjectMember(ProjectMember memberToAdd)
    {
        ProjectMember memberDb = _mapper.Map<ProjectMember>(memberToAdd);
        _repository.AddEntity(memberDb);
        if (_repository.SaveChanges())
        {
            return Ok(memberDb);
        }
        return BadRequest();
    }

    [HttpDelete("DeleteProjectMember/{projectMemberId}")]
    public ActionResult DeleteProjectMember(int projectMemberId)
    {
        ProjectMember? memberDb = _projectMemberRepository.GetSingleProjectMember(projectMemberId);
        if (memberDb != null)
        {
            _repository.RemoveEntity(memberDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}