using System.Threading.Tasks;
using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.Domain.Auth
{
    public class AuthService
    {
        private readonly CleanPlanetDbContext _db;
        public AuthService(CleanPlanetDbContext db) => _db = db;

        /// <summary>Текущий вошедший пользователь (null, если не вошли).</summary>
        public CleanPlanet.Data.Entities.Сотрудник? CurrentUser { get; private set; }

        /// <summary>Попытка входа. При успехе заполняет CurrentUser и возвращает объект пользователя, иначе null.</summary>
        public async Task<CleanPlanet.Data.Entities.Сотрудник?> LoginAsync(string login, string password)
        {
            var user = await _db.Сотрудники.FirstOrDefaultAsync(x => x.Логин == login);
            if (user is null || user.Пароль is null) return null;

            if (!PasswordHasher.Verify(password, user.Пароль))
                return null;

            CurrentUser = user; // ВАЖНО: сохраняем текущего
            return user;
        }

        /// <summary>Выход из системы: очищает CurrentUser.</summary>
        public void Logout() => CurrentUser = null;

        /// <summary>Нормализованное имя роли: Admin / Manager / и т.п. (или null, если роли нет).</summary>
        public string? GetNormalizedRole()
        {
            var role = CurrentUser?.Роль?.Trim();
            if (string.IsNullOrWhiteSpace(role)) return null;

            var r = role.ToLowerInvariant();
            if (r is "админ" or "администратор") return "Admin";
            if (r is "менеджер") return "Manager";
            if (r is "admin" or "manager") return char.ToUpperInvariant(r[0]) + r[1..];
            return role; // что-то своё — вернём как есть
        }
    }
}
