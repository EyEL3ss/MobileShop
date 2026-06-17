using System;
using System.Collections.Generic;
using System.Text;
using TestAppDiplom.Classes;

namespace TestAppDiplom.InterfaceServices
{
    public interface IUserService
    {
        Task<User> GetUserByIdAsync(int id);
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByPhoneAsync(string phone);
        Task<bool> IsLoginExistsAsync(string login);
        Task<User> AuthenticateAsync(string login, string password);
        Task<AuthResult> AuthenticateWithDetailsAsync(string login, string password);
        Task<User> RegisterAsync(User user, string password);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    }
}
