using HardwareRental.Models;

namespace HardwareRental.Services.UserService;

public interface IUserService
{
    public void AddUser(User user);
    public User GetUserById(int userId);
    public List<User> GetUsers();
}