using AutoMapper;
using TaskManager.Doamin;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Api.Controllers;
[ApiController]
[Route("[controller]")]
public class ActivityLogsController : ControllerBase
{
    private readonly IActivityLogRepository _activityLogRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;
    public ActivityLogsController(
        IActivityLogRepository activityLogRepository,
        IRepository repository,
        IMapper mapper)
    {
        _activityLogRepository = activityLogRepository;
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("GetActivityLogsForTask/{taskId}")]
    public IEnumerable<ActivityLog> GetActivityLogsForTask(int taskId )
    {
        return _activityLogRepository.GetLogsByTask(taskId);
    }

    [HttpPost("AddActivityLog")]
    public ActionResult AddActivityLog(ActivityLog activityLogToAdd)
    {
        ActivityLog activityLogDb = _mapper.Map<ActivityLog>(activityLogToAdd);
        _repository.AddEntity(activityLogDb);
        if (_repository.SaveChanges())
        {
            return Ok();
        }
        return BadRequest();
    }
}