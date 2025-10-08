using CleanPlanet.Domain.Services.Materials;
using Xunit;

namespace CleanPlanet.Tests;

public class _01_PositiveMaterialCalculatorTests
{
    private readonly MaterialRequirementCalculator _calc = new();

    [Fact(DisplayName = "P3: Материалы — округление вверх (Ceiling)")]
    public void Material_Ceiling_RoundsUp()
    {
        // need = product(1.1) * K(1.0) * count(1) * (1+0/100) = 1.1 -> ceil = 2
        var q = _calc.CalculateRequiredMaterialExplicit(1, 1, 1, 1.0, 0.0, 1.1);
        Assert.Equal(2, q);
    }
}
