using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.Domain.Logging;

public class DbLogWriter : ILogWriter
{
    private readonly CleanPlanetDbContext _db;
    public DbLogWriter(CleanPlanetDbContext db) => _db = db;

    public async Task WriteAsync(string user, string action, string details)
    {
        // Требуется вручную созданная таблица [Журнал] (см. README)
        await _db.Database.ExecuteSqlRawAsync(
            "IF OBJECT_ID(N'[Журнал]', 'U') IS NOT NULL " +
            "INSERT INTO [Журнал] ([Пользователь],[Действие],[Подробности],[Момент]) VALUES ({0},{1},{2},GETDATE())",
            user, action, details);
    }
}
