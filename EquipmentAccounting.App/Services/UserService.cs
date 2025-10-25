using EquipmentAccounting.Core.Context;
using EquipmentAccounting.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccounting.App.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Регистрирует нового пользователя. Возвращает true — если успешно.
        /// </summary>
        public async Task<(bool Success, string? Error)> RegisterAsync(string username, string password, string? role = "User")
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (false, "Имя пользователя и пароль обязательны.");

            username = username.Trim();

            if (await _context.Users.AnyAsync(u => u.Username == username))
                return (false, "Пользователь с таким именем уже существует.");

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = string.IsNullOrWhiteSpace(role) ? "User" : role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        /// <summary>
        /// Простая утилита: получить пользователя по имени
        /// </summary>
        public async Task<User?> GetByUsernameAsync(string username)
            => await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
    }
}
