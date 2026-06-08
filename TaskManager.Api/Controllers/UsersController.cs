using AutoMapper;
using TaskManager.Data;
using TaskManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Controllers;
[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IRepository _repository;
    private readonly IMapper _mapper;
    public UserController(
        IUserRepository userRepository,
        IRepository repository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _repository = repository;
        _mapper = mapper;
    }
    [HttpGet("GetUsers")]
    public IEnumerable<User> GetUsers()
    {
        return _userRepository.GetUsers();
    }
    [HttpGet("GetSingleUser/{userId}")]
    public ActionResult<User> GetSingleUser(int userId)
    {
        User? user = _userRepository.GetSingleUser(userId);
        if (user != null)
        {
            return Ok(user);
        }
        return NotFound();
    }
    [HttpPost("AddUser")]
    public ActionResult AddUser(User userToAdd)
    {
        User userDb = _mapper.Map<User>(userToAdd);
        _repository.AddEntity(userDb);
        if (_repository.SaveChanges())
        {
            return CreatedAtAction(
                nameof(GetSingleUser),
                new { userId = userDb.UserId },
                userDb
            );
        }
        return BadRequest();
    }
    [HttpPut("EditUser")]
    public IActionResult EditUser(User user)
    {
        User? userDb = _userRepository.GetSingleUser(user.UserId);
        if (userDb != null)
        {
            userDb.IsActive = user.IsActive;
            userDb.FirstName = user.FirstName;
            userDb.LastName = user.LastName;
            userDb.Email = user.Email;
            if (_repository.SaveChanges())
            {
                return Ok();
            } 
            throw new Exception("Failed to Update User");
        }
        throw new Exception("Failed to Get User");
    }
    [HttpDelete("DeleteUser/{userId}")]
    public ActionResult DeleteUser(int userId)
    {
        User? userDb = _userRepository.GetSingleUser(userId);
        if (userDb != null)
        {
            _repository.RemoveEntity(userDb);
            if (_repository.SaveChanges())
            {
                return Ok();
            }
            return BadRequest();
        }
        return NotFound();
    }
}