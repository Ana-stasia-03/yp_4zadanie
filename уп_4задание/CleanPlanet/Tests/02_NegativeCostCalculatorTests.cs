using System.Threading.Tasks;
using CleanPlanet.Data;
using CleanPlanet.Domain.Services.Pricing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CleanPlanet.Tests;

public class _02_NegativeCostCalculatorTests
{
    private static CleanPlanetDbContext Ctx(SqliteConnection conn) =>
        new(new DbContextOptionsBuilder<CleanPlanetDbContext>().UseSqlite(conn).Options);

    [Fact(DisplayName = "N1: Себестоимость — услуга не найдена -> -1")]
    public async Task Cost_ServiceNotFound_ReturnsMinus1()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        using var db = Ctx(conn);

        // Создаём все 3 таблицы, но не вставляем услугу с ID=42
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE [Услуги]([ID_Услуги] INTEGER PRIMARY KEY, [Норма_времени] REAL);
CREATE TABLE [Материалы]([ID_Материала] INTEGER PRIMARY KEY, [Наименование] TEXT, [Цена] REAL);
CREATE TABLE [Нормы_материалов]([ID_Нормы] INTEGER PRIMARY KEY, [ID_Услуги] INTEGER, [ID_Материала] INTEGER, [Норма] REAL);
");

        var calc = new CostCalculator(db);
        var total = await calc.CalculateServiceCostAsync(42, 500m);
        Assert.Equal(-1m, total);
    }

    [Fact(DisplayName = "N2: Себестоимость — отрицательная ставка -> отрицательный итог (текущее поведение)")]
    public async Task Cost_NegativeRate_ComputesNegative()
    {
        using var conn = new SqliteConnection("DataSource=:memory:");
        await conn.OpenAsync();
        using var db = Ctx(conn);

        // Создаём все 3 таблицы; услуга есть, но норм нет (пустые таблицы Материалы/Нормы)
        await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE [Услуги]([ID_Услуги] INTEGER PRIMARY KEY, [Норма_времени] REAL);
CREATE TABLE [Материалы]([ID_Материала] INTEGER PRIMARY KEY, [Наименование] TEXT, [Цена] REAL);
CREATE TABLE [Нормы_материалов]([ID_Нормы] INTEGER PRIMARY KEY, [ID_Услуги] INTEGER, [ID_Материала] INTEGER, [Норма] REAL);

INSERT INTO [Услуги]([ID_Услуги],[Норма_времени]) VALUES(1,1.0);
");

        var calc = new CostCalculator(db);
        var total = await calc.CalculateServiceCostAsync(1, -10m);
        Assert.Equal(-10m, total); // если добавите в сервис проверку ставки < 0 => вернётся -1m
    }
}
