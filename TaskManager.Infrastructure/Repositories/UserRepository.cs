using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetUsers();
        User? GetSingleUser(int userId);
    }
    public class UserRepository : IUserRepository
    {
        private readonly DataContextEF _context;
        public UserRepository(DataContextEF context)
        {
            _context = context;
        }
        public IEnumerable<User> GetUsers()
        {
            return _context.Users.ToList();
        }
        public User? GetSingleUser(int userId)
        {
            return _context.Users.FirstOrDefault(u => u.UserId == userId);
        }
    }
}