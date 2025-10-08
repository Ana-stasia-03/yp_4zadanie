using CleanPlanet.Domain.Services.Materials;
using Xunit;

namespace CleanPlanet.Tests;

public class _02_NegativeMaterialCalculatorTests
{
    private readonly MaterialRequirementCalculator _calc = new();

    [Fact(DisplayName = "N3: Материалы — пустые/нулевые параметры -> -1")]
    public void Material_EmptyOrZeroParams_ReturnsMinus1()
    {
        var q1 = _calc.CalculateRequiredMaterialExplicit(1, 1, 10, 1.0, 0.0 /* нет params */);
        var q2 = _calc.CalculateRequiredMaterialExplicit(1, 1, 10, 1.0, 0.0, 0.0);
        Assert.Equal(-1, q1);
        Assert.Equal(-1, q2);
    }
}
