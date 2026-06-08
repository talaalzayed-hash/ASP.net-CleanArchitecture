using AutoMapper;
using TaskManager.Domain;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers;
[ApiController]
[Route("[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;
    public ProjectController(
        IProjectRepository projectRepository,
        IRepository repository,
        IMapper mapper)
    {
        _projectRepository = projectRepository;
        _repository = repository;
        _mapper = mapper;
    }
    [HttpGet("GetSingleProject/{projectId}")]
    public ActionResult<Project> GetSingleProject(int projectId)
    {
        Project? projectDb = _projectRepository.GetSingleProject(projectId);

        if (projectDb != null)
        {
            return Ok(projectDb);
        }
        return NotFound();
    }
    [HttpGet("GetProjectsByUser/{userId}")]
    public IEnumerable<Project> GetProjectsByUser(int userId)
    {
        return _projectRepository.GetProjectsByUser(userId);
    }
    [HttpPost("AddProject")]
    public ActionResult AddProject(Project projectToAdd)
    {
        Project projectDb = _mapper.Map<Project>(projectToAdd);
        _repository.AddEntity(projectDb);
        if (_repository.SaveChanges())
        {
            return Ok();
        }
        return BadRequest();
    }
    [HttpPut("EditProject")]
    public IActionResult EditProject(Project project)
    {
        Project? projectDb = _projectRepository.GetSingleProject(project.ProjectId);
        if (projectDb != null)
        {
            projectDb.ProjectName = project.ProjectName;
            projectDb.Description = project.Description;
            projectDb.StartDate = project.StartDate;
            projectDb.EndDate = project.EndDate ;
            projectDb.IsArchived = project.IsArchived;
            projectDb.CreatedByUserId = project.CreatedByUserId;
            projectDb.CreatedAt = project.CreatedAt;
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            throw new Exception("Failed to Update Project");
        }
        return NotFound();
    }
    [HttpDelete("DeleteProject/{projectId}")]
    public ActionResult DeleteProject(int projectId)
    {
        Project? projectDb = _projectRepository.GetSingleProject(projectId);
        if (projectDb != null)
        {
            _repository.RemoveEntity(projectDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}