using AutoMapper;
using TaskManager.Domain;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers;

[ApiController]
[Route("[controller]")]
public class PrioritiesController : ControllerBase
{
    private readonly IPriorityRepository _priorityRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;

    public PrioritiesController(
        IPriorityRepository priorityRepository,
        IRepository repository,
        IMapper mapper)
    {
        _priorityRepository = priorityRepository;
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("GetPriorities")]
    public IEnumerable<Priority> GetPriorities()
    {
        return _priorityRepository.GetPriorities();
    }

    [HttpGet("GetSinglePriority/{priorityId}")]
    public ActionResult<Priority> GetSinglePriority(int priorityId)
    {
        Priority? priorityDb = _priorityRepository.GetSinglePriority(priorityId);
        if (priorityDb != null)
        {
            return Ok(priorityDb);
        }
        return NotFound();
    }

    [HttpPost("AddPriority")]
    public ActionResult AddPriority(Priority priorityToAdd)
    {
        Priority priorityDb = _mapper.Map<Priority>(priorityToAdd);
        _repository.AddEntity(priorityDb);
        if (_repository.SaveChanges())
        {
            return Ok();
        }
        return BadRequest();
    }

    [HttpPut("EditPriority")]
    public IActionResult EditPriority(Priority priority)
    {
        Priority? priorityDb = _priorityRepository.GetSinglePriority(priority.PriorityId);

        if (priorityDb != null)
        {
            priorityDb.PriorityName = priority.PriorityName;
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            throw new Exception("Failed to Update Priority");
        }
        return NotFound();
    }

    [HttpDelete("DeletePriority/{priorityId}")]
    public ActionResult DeletePriority(int priorityId)
    {
        Priority? priorityDb = _priorityRepository.GetSinglePriority(priorityId);
        if (priorityDb != null)
        {
            _repository.RemoveEntity(priorityDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}