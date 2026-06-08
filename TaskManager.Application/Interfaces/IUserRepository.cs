using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IUserRepository : IRepository
{
    IEnumerable<User> GetUsers();
    User? GetSingleUser(int userId);
}