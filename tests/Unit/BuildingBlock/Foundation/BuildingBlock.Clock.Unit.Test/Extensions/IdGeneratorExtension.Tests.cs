namespace BuildingBlock.Clock.Unit.Test.Extensions;

/// <summary>Tests for <see cref="IdGeneratorExtension"/>.</summary>
public sealed class IdGeneratorExtensionTests
{
    [Fact]
    public void AddIdGenerator_WithNullServices_ShouldThrowArgumentNullException()
    {
        IServiceCollection services = null!;

        var act = () => services.AddIdGenerator();

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("services");
    }

    [Fact]
    public void AddIdGenerator_ShouldRegisterIIdGeneratorAsSingleton()
    {
        var services = new ServiceCollection();

        services.AddIdGenerator();

        var provider = services.BuildServiceProvider();
        var generator1 = provider.GetRequiredService<IIdGenerator>();
        var generator2 = provider.GetRequiredService<IIdGenerator>();

        generator1.Should().BeSameAs(generator2);
        generator1.Should().BeOfType<GuidIdGenerator>();
    }

    [Fact]
    public void AddIdGenerator_CalledTwice_ShouldNotDuplicateRegistrations()
    {
        var services = new ServiceCollection();

        services.AddIdGenerator();
        services.AddIdGenerator();

        var descriptorCount = services.Count(d => d.ServiceType == typeof(IIdGenerator));

        descriptorCount.Should().Be(1);
    }

    [Fact]
    public void AddIdGenerator_WithExistingGenerator_ShouldKeepExisting()
    {
        var services = new ServiceCollection();
        var customGenerator = new TestIdGenerator();

        services.AddSingleton<IIdGenerator>(customGenerator);
        services.AddIdGenerator();

        var provider = services.BuildServiceProvider();
        var generator = provider.GetRequiredService<IIdGenerator>();

        generator.Should().BeSameAs(customGenerator);
    }

    [Fact]
    public void AddIdGenerator_ShouldReturnSameServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddIdGenerator();

        result.Should().BeSameAs(services);
    }

    private sealed class TestIdGenerator : IIdGenerator
    {
        public Guid NewGuid() => Guid.Empty;
        public string NewId(string prefix) => $"{prefix}_test";
    }
}