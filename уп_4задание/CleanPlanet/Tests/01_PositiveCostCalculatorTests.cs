using System.Threading.Tasks;
using CleanPlanet.Data;
using CleanPlanet.Domain.Services.Pricing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CleanPlanet.Tests;

public class _01_PositiveCostCalculatorTests
{
    private static CleanPlanetDbContext Ctx(SqliteConnection conn) =>
        new(new DbContextOptionsBuilder<CleanPlanetDbContext>().UseSqlite(conn).Options);

    private static async Task SeedFullAsync(CleanPlanetDbContext db)
    {
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE [Услуги]([ID_Услуги] INTEGER PRIMARY KEY, [Наименование] TEXT, [Норма_времени] REAL);
CREATE TABLE [Материалы]([ID_Материала] INTEGER PRIMARY KEY, [Наименование] TEXT, [Цена] REAL);
CREATE TABLE [Нормы_материалов]([ID_Нормы] INTEGER PRIMARY KEY, [ID_Услуги] INTEGER, [ID_Материала] INTEGER, [Норма] REAL);

INSERT INTO [Услуги]([ID_Услуги],[Наименование],[Норма_времени]) VALUES(1,'Стирка',1.2);
INSERT INTO [Материалы]([ID_Материала],[Наименование],[Цена]) VALUES(1,'Порошок',100),(2,'Пятновыводитель',250);
INSERT INTO [Нормы_материалов]([ID_Услуги],[ID_Материала],[Норма]) VALUES(1,1,0.5),(1,2,0.2);
");
    }

    [Fact(DisplayName = "P1: Себестоимость = 700 (материалы + труд)")]
    public async Task Cost_WithMaterials_AndLabor_700()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        using var db = Ctx(conn);
        await SeedFullAsync(db);

        var calc = new CostCalculator(db);
        var total = await calc.CalculateServiceCostAsync(1, 500m);
        Assert.Equal(700m, total);
    }

    [Fact(DisplayName = "P2: Себестоимость = 800 (только труд)")]
    public async Task Cost_LaborOnly_800()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        using var db = Ctx(conn);

        // ВАЖНО: создаём ПУСТЫЕ Материалы/Нормы_материалов, чтобы JOIN не падал
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE [Услуги]([ID_Услуги] INTEGER PRIMARY KEY, [Наименование] TEXT, [Норма_времени] REAL);
CREATE TABLE [Материалы]([ID_Материала] INTEGER PRIMARY KEY, [Наименование] TEXT, [Цена] REAL);
CREATE TABLE [Нормы_материалов]([ID_Нормы] INTEGER PRIMARY KEY, [ID_Услуги] INTEGER, [ID_Материала] INTEGER, [Норма] REAL);

INSERT INTO [Услуги]([ID_Услуги],[Наименование],[Норма_времени]) VALUES(1,'Глажка',2.0);
-- Таблицы Материалы/Нормы_материалов оставляем пустыми
");

        var calc = new CostCalculator(db);
        var total = await calc.CalculateServiceCostAsync(1, 400m);
        Assert.Equal(800m, total);
    }
}
