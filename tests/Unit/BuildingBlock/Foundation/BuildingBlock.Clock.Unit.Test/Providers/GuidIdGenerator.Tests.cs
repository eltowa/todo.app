namespace BuildingBlock.Clock.Unit.Test.Providers;

/// <summary>Tests for <see cref="GuidIdGenerator"/>.</summary>
public sealed class GuidIdGeneratorTests
{
    private readonly GuidIdGenerator _generator = new();

    [Fact]
    public void NewGuid_ShouldReturnNonEmptyGuid()
    {
        var guid = _generator.NewGuid();

        guid.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void NewGuid_ShouldReturnUniqueGuids()
    {
        var guid1 = _generator.NewGuid();
        var guid2 = _generator.NewGuid();

        guid1.Should().NotBe(guid2);
    }

    [Fact]
    public void NewGuid_MultipleCalls_ShouldReturnDistinctGuids()
    {
        var guids = Enumerable.Range(0, 100).Select(_ => _generator.NewGuid()).ToList();

        guids.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void NewId_WithValidPrefix_ShouldReturnPrefixedId()
    {
        var id = _generator.NewId("ord");

        id.Should().StartWith("ord_");
        id.Length.Should().BeGreaterThan("ord_".Length);
    }

    [Fact]
    public void NewId_WithValidPrefix_ShouldContainValidGuidPart()
    {
        var id = _generator.NewId("usr");
        var guidPart = id["usr_".Length..];

        Guid.TryParse(guidPart, out var guid).Should().BeTrue();
        guid.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void NewId_WithDifferentPrefixes_ShouldHaveCorrectPrefix()
    {
        var orderId = _generator.NewId("ord");
        var userId = _generator.NewId("usr");
        var productId = _generator.NewId("prd");

        orderId.Should().StartWith("ord_");
        userId.Should().StartWith("usr_");
        productId.Should().StartWith("prd_");
    }

    [Fact]
    public void NewId_MultipleCallsWithSamePrefix_ShouldReturnUniqueIds()
    {
        var id1 = _generator.NewId("test");
        var id2 = _generator.NewId("test");

        id1.Should().NotBe(id2);
    }

    [Fact]
    public void NewId_WithNullPrefix_ShouldThrowArgumentException()
    {
        var act = () => _generator.NewId(null!);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("prefix");
    }

    [Fact]
    public void NewId_WithEmptyPrefix_ShouldThrowArgumentException()
    {
        var act = () => _generator.NewId(string.Empty);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("prefix");
    }

    [Fact]
    public void NewId_WithWhitespacePrefix_ShouldThrowArgumentException()
    {
        var act = () => _generator.NewId("   ");

        act.Should().Throw<ArgumentException>()
            .WithParameterName("prefix");
    }

    [Fact]
    public void NewId_WithTabPrefix_ShouldThrowArgumentException()
    {
        var act = () => _generator.NewId("\t");

        act.Should().Throw<ArgumentException>()
            .WithParameterName("prefix");
    }

    [Fact]
    public void NewId_WithNewlinePrefix_ShouldThrowArgumentException()
    {
        var act = () => _generator.NewId("\n");

        act.Should().Throw<ArgumentException>()
            .WithParameterName("prefix");
    }

    [Fact]
    public void ImplementsIIdGenerator_ShouldBeAssignable()
    {
        _generator.Should().BeAssignableTo<IIdGenerator>();
    }

    [Fact]
    public void NewGuid_AndNewId_ShouldGenerateDifferentValues()
    {
        var guid = _generator.NewGuid();
        var id = _generator.NewId("test");

        id.Should().NotBe(guid.ToString());
        id.Should().NotBe(guid.ToString("N"));
    }
}