using System;

namespace CleanPlanet.Domain.Services.Materials
{
    public class MaterialRequirementCalculator
    {
        /// <summary>
        /// Произведение параметров * K_услуги * количество * (1 + перерасход/100), округление вверх.
        /// Возвращает -1 при некорректных данных.
        /// </summary>
        public int CalculateRequiredMaterialExplicit(
            int serviceTypeId,
            int materialTypeId,
            int servicesCount,
            double serviceCoefficient,
            double materialOverusePercent,
            params double[] serviceParams)
        {
            if (serviceTypeId <= 0 || materialTypeId <= 0 || servicesCount <= 0) return -1;
            if (serviceCoefficient <= 0) return -1;
            if (serviceParams == null || serviceParams.Length == 0) return -1;
            foreach (var p in serviceParams)
                if (p <= 0 || double.IsNaN(p) || double.IsInfinity(p)) return -1;

            double product = 1.0;
            foreach (var p in serviceParams) product *= p;

            var needPerService = product * serviceCoefficient;
            var needTotal = needPerService * servicesCount;

            var kOver = 1.0 + materialOverusePercent / 100.0;
            needTotal *= kOver;

            if (needTotal <= 0 || double.IsNaN(needTotal) || double.IsInfinity(needTotal)) return -1;
            return (int)Math.Ceiling(needTotal);
        }
    }
}
