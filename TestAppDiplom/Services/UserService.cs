using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using TestAppDiplom.Classes;
using TestAppDiplom.InterfaceServices;
using Microsoft.EntityFrameworkCore;

namespace TestAppDiplom.Services
{
    public class UserService : IUserService
    {
        private readonly IDbContextFactory<DbConnection> _contextFactory;

        public UserService(IDbContextFactory<DbConnection> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            return await context.Users.FindAsync(id);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserByPhoneAsync(string phone)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            return await context.Users
                .FirstOrDefaultAsync(u => u.Phone == phone);
        }

        public async Task<bool> IsLoginExistsAsync(string login)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var normalizedLogin = NormalizeLogin(login);
            var normalizedPhone = NormalizePhone(login);

            return await context.Users.AnyAsync(u =>
                (u.Email ?? string.Empty).ToLower() == normalizedLogin ||
                (u.Phone ?? string.Empty) == normalizedLogin ||
                (u.Phone ?? string.Empty) == normalizedPhone);
        }

        public async Task<User> AuthenticateAsync(string login, string password)
        {
            var result = await AuthenticateWithDetailsAsync(login, password);
            return result.User;
        }

        public async Task<AuthResult> AuthenticateWithDetailsAsync(string login, string password)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var normalizedLogin = NormalizeLogin(login);
            var normalizedPhone = NormalizePhone(login);

            Debug.WriteLine("=== AUTHENTICATION START ===");
            Debug.WriteLine($"Login: {normalizedLogin}");

            var user = await context.Users
                .FirstOrDefaultAsync(u =>
                    (u.Email ?? string.Empty).ToLower() == normalizedLogin ||
                    (u.Phone ?? string.Empty) == normalizedLogin ||
                    (u.Phone ?? string.Empty) == normalizedPhone);

            if (user == null)
            {
                Debug.WriteLine("Authentication failed: user not found.");
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Пользователь с таким логином не найден."
                };
            }

            if (!VerifyPassword(password, user.PasswordHash))
            {
                Debug.WriteLine("Authentication failed: invalid password.");
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Неверный пароль."
                };
            }

            if (user.IsActive != true)
            {
                Debug.WriteLine("Authentication failed: user inactive.");
                return new AuthResult
                {
                    Success = false,
                    ErrorMessage = "Пользователь неактивен."
                };
            }

            user.LastLogin = DateTime.UtcNow;
            await context.SaveChangesAsync();

            Debug.WriteLine("Authentication successful.");
            return new AuthResult
            {
                Success = true,
                User = user
            };
        }

        public async Task<User> RegisterAsync(User user, string password)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();

            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;
            user.Role = "customer";

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            user.UpdatedAt = DateTime.UtcNow;
            context.Users.Update(user);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.Users.FindAsync(userId);
            if (user == null) return false;
            if (!VerifyPassword(oldPassword, user.PasswordHash)) return false;

            user.PasswordHash = HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;

            return await context.SaveChangesAsync() > 0;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        private string NormalizeLogin(string login)
        {
            return (login ?? string.Empty).Trim().ToLowerInvariant();
        }

        private string NormalizePhone(string login)
        {
            var value = (login ?? string.Empty).Trim();
            var builder = new StringBuilder(value.Length);

            foreach (var character in value)
            {
                if (char.IsDigit(character))
                {
                    builder.Append(character);
                }
            }

            return builder.ToString();
        }
    }
}
