using AutoMapper;
using TaskManager.Domain;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers;

[ApiController]
[Route("[controller]")]
public class TaskController : ControllerBase
{
    private readonly  IActivityLogRepository _activityLogRepository;    
    private readonly ITaskRepository _taskRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;

    public TaskController(
        ITaskRepository taskRepository,
        IRepository repository,
        IMapper mapper,        
        IActivityLogRepository activityLogRepository)
    {
        _taskRepository = taskRepository;
        _repository = repository;
        _mapper = mapper;
        _activityLogRepository = activityLogRepository;
    }

    [HttpGet("GetSingleTask/{taskId}")]
    public ActionResult<TaskInfo> GetSingleTask(int taskId)
    {
        TaskInfo? task = _taskRepository.GetSingleTask(taskId);

        if (task != null)
        {
            return Ok(task);
        }

        return NotFound();
    }
    [HttpGet("GetTasksByUser/{userId}")]
    public IEnumerable<TaskInfo> GetTasksByUser(int userId)
    {
        return _taskRepository.GetTasksByUser(userId);
    }
    [HttpPost("AddTask")]
    public ActionResult AddTask(TaskInfo taskToAdd)
    {
        TaskInfo taskDb = _mapper.Map<TaskInfo>(taskToAdd);
        _repository.AddEntity(taskDb);
        if (_repository.SaveChanges())
        {
            ActivityLog log = new ActivityLog
            {
                TaskId = taskDb.TaskId,
                ActionType = "Created",
                NewValue = taskDb.Title,
                ActionByUserId = taskDb.CreatedByUserId
            };
            _repository.AddEntity(log);
            _repository.SaveChanges();
            return Ok();      
        }
        return BadRequest();
    }
    [HttpPut("EditTask")]
    public IActionResult EditTask(TaskInfo task)
    {
        TaskInfo? taskDb = _taskRepository.GetSingleTask(task.TaskId);
        if (taskDb != null)
        {
            if (taskDb.TaskStatusId != task.TaskStatusId)
            {
                ActivityLog log = new ActivityLog
                {
                    TaskId = task.TaskId,
                    ActionType = "StatusChanged",
                    OldValue = taskDb.TaskStatusId.ToString(),
                    NewValue = task.TaskStatusId.ToString(),
                    ActionByUserId = task.CreatedByUserId
                };

                _repository.AddEntity(log);
            }
            taskDb.Title = task.Title;
            taskDb.Description = task.Description;
            taskDb.TaskStatusId = task.TaskStatusId;
            taskDb.PriorityId = task.PriorityId;
            taskDb.AssignedToUserId = task.AssignedToUserId;
            taskDb.DueDate = task.DueDate;
            taskDb.EstimatedHours = task.EstimatedHours;
            taskDb.ActualHours = task.ActualHours;
            taskDb.UpdatedAt = DateTime.Now;
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            throw new Exception("Failed to Update Task");
        }
        throw new Exception("Failed to Get Task");
    }
    [HttpDelete("DeleteTask/{taskId}")]
    public ActionResult DeleteTask(int taskId)
    {
        TaskInfo? taskDb = _taskRepository.GetSingleTask(taskId);
        if (taskDb != null)
        {
            var logs = _activityLogRepository.GetLogsByTask(taskId);
            if (logs != null)
            {
                foreach (var log in logs)
                {
                    _repository.RemoveEntity(log);
                }
            }
            ActivityLog logDelete = new ActivityLog
            {
                TaskId = taskId,
                ActionType = "Deleted",
                OldValue = taskDb.Title,
                ActionByUserId = taskDb.CreatedByUserId
            };
            _repository.RemoveEntity(taskDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}
