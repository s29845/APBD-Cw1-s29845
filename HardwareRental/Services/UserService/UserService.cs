using HardwareRental.Exceptions;
using HardwareRental.Models;

namespace HardwareRental.Services.UserService;

public class UserService : IUserService
{
    private readonly List<User> _users = [];

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public User GetUserById(int userId)
    {
        var user = _users.FirstOrDefault(x => x.Id == userId);
        return user ?? throw new UserNotFoundException(userId);
    }

    public List<User> GetUsers()
    {
        return _users;
    }
}