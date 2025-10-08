using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using CleanPlanet.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanPlanet.Domain.Services.Pricing
{
    public class CostCalculator
    {
        private readonly CleanPlanetDbContext _db;
        public CostCalculator(CleanPlanetDbContext db) => _db = db;

        /// <summary>
        /// Себестоимость = Σ(норма_материала_i * текущая_цена_i) + (норма времени * часовая ставка).
        /// Возвращает -1, если услуга не найдена.
        /// </summary>
        public async Task<decimal> CalculateServiceCostAsync(int serviceId, decimal hourlyRate)
        {
            await using var conn = _db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync();

            // 1) Проверка наличия услуги
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT CASE WHEN EXISTS(SELECT 1 FROM [Услуги] WHERE [ID_Услуги]=@id) THEN 1 ELSE 0 END";
                var p = cmd.CreateParameter();
                p.ParameterName = "@id";
                p.Value = serviceId;
                cmd.Parameters.Add(p);

                var exists = Convert.ToInt32(await cmd.ExecuteScalarAsync(), CultureInfo.InvariantCulture) == 1;
                if (!exists) return -1m;
            }

            // 2) Норма времени (NULL -> 0)
            decimal normHours = 0m;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COALESCE(CAST([Норма_времени] AS decimal(18,4)), 0) FROM [Услуги] WHERE [ID_Услуги]=@id";
                var p = cmd.CreateParameter(); p.ParameterName = "@id"; p.Value = serviceId; cmd.Parameters.Add(p);
                var obj = await cmd.ExecuteScalarAsync();
                if (obj != null && obj != DBNull.Value)
                    normHours = Convert.ToDecimal(obj, CultureInfo.InvariantCulture);
            }

            // 3) Стоимость материалов
            decimal materialsCost = 0m;
            await using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText =
                    @"SELECT COALESCE(SUM(CAST(n.[Норма] AS decimal(18,6)) * m.[Цена]), 0)
                      FROM [Нормы_материалов] n
                      JOIN [Материалы] m ON m.[ID_Материала] = n.[ID_Материала]
                      WHERE n.[ID_Услуги] = @id";
                var p = cmd.CreateParameter(); p.ParameterName = "@id"; p.Value = serviceId; cmd.Parameters.Add(p);
                var obj = await cmd.ExecuteScalarAsync();
                if (obj != null && obj != DBNull.Value)
                    materialsCost = Convert.ToDecimal(obj, CultureInfo.InvariantCulture);
            }

            return materialsCost + normHours * hourlyRate;
        }
    }
}
