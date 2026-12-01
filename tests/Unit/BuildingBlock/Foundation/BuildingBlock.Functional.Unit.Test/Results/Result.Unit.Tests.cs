namespace BuildingBlock.Functional.Unit.Test.Results;

using BuildingBlock.Functional.Results;
using Xunit;

public sealed class ResultUnitTests
{
    [Fact]
    public void Unit_Value_IsDefault()
    {
        Unit.Value.Should().Be(default(Unit));
    }
}
