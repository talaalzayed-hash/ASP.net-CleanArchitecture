using AutoMapper;
using TaskManager.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TaskManager.Controllers;

[ApiController]
[Route("[controller]")]
public class TaskStatusesController : ControllerBase
{
    private readonly ITaskStatusRepository _taskStatusRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;
    public TaskStatusesController(
        ITaskStatusRepository taskStatusRepository,
        IRepository repository,
        IMapper mapper)
    {
        _taskStatusRepository = taskStatusRepository;
        _repository = repository;
        _mapper = mapper;
    }
    [HttpGet("GetTaskStatuses")]
    public IEnumerable<TasksStatus> GetTaskStatuses()
    {
        return _taskStatusRepository.GetTaskStatuses();
    }
    [HttpGet("GetSingleTaskStatus/{taskStatusId}")]
    public ActionResult<TasksStatus> GetSingleTaskStatus(int taskStatusId)
    {
        TasksStatus? statusDb = _taskStatusRepository.GetSingleTaskStatus(taskStatusId);

        if (statusDb != null)
        {
            return Ok(statusDb);
        }

        return NotFound();
    }
    [HttpPost("AddTaskStatus")]
    public ActionResult AddTaskStatus(TasksStatus statusToAdd)
    {
        TasksStatus statusDb = _mapper.Map<TasksStatus>(statusToAdd);
        _repository.AddEntity(statusDb);
        if (_repository.SaveChanges())
        {
            return Ok();
        }
        return BadRequest();
    }
    [HttpPut("EditTaskStatus")]
    public IActionResult EditTaskStatus(TasksStatus status)
    {
        TasksStatus? statusDb = _taskStatusRepository.GetSingleTaskStatus(status.TaskStatusId);
        if (statusDb != null)
        {
            statusDb.StatusName = status.StatusName;            
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            throw new Exception("Failed to Update Task Status");
        }
        return NotFound();
    }
    [HttpDelete("DeleteTaskStatus/{taskStatusId}")]
    public ActionResult DeleteTaskStatus(int taskStatusId)
    {
        TasksStatus? statusDb = _taskStatusRepository.GetSingleTaskStatus(taskStatusId);
        if (statusDb != null)
        {
            _repository.RemoveEntity(statusDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}