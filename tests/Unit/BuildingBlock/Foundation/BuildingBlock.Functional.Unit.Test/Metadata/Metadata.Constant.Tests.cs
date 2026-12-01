namespace BuildingBlock.Functional.Unit.Test.Metadata;

using BuildingBlock.Functional.Metadata;

public sealed class MetadataConstantTests
{
    [Fact]
    public void Key_Required_ExposesExpectedValues()
    {
        MetadataConstant.Key.Required.Default.Should().BeTrue();
        MetadataConstant.Key.Required.Code.Should().Be("metadata.key.required");
        MetadataConstant.Key.Required.Message.Should().Be("The key is required.");
    }

    [Fact]
    public void Key_Length_ExposesExpectedValues()
    {
        MetadataConstant.Key.Length.Min.Should().Be(1);
        MetadataConstant.Key.Length.Max.Should().Be(255);
        MetadataConstant.Key.Length.Code.Should().Be("metadata.key.length");
        MetadataConstant.Key.Length.Message.Should().Be("The key length is invalid.");
    }

    [Fact]
    public void Value_Required_ExposesExpectedValues()
    {
        MetadataConstant.Value.Required.Default.Should().BeFalse();
        MetadataConstant.Value.Required.Code.Should().Be("metadata.value.required");
        MetadataConstant.Value.Required.Message.Should().Be("The value is required.");
    }

    [Fact]
    public void Value_NotNull_ExposesExpectedValues()
    {
        MetadataConstant.Value.NotNull.Default.Should().BeFalse();
        MetadataConstant.Value.NotNull.Code.Should().Be("metadata.value.notnull");
        MetadataConstant.Value.NotNull.Message.Should().Be("The value cannot be null.");
    }

    [Fact]
    public void Parameter_Required_ExposesExpectedDefault()
    {
        MetadataConstant.Parameter.Required.Default.Should().BeTrue();
    }

    [Theory]
    [InlineData("parameters", "metadata.parameters.required")]
    [InlineData("metadata", "metadata.metadata.required")]
    public void Parameter_Required_Code_UsesParameterName(string parameter, string expected)
    {
        MetadataConstant.Parameter.Required.Code(parameter).Should().Be(expected);
    }

    [Theory]
    [InlineData("parameters", "The parameter 'parameters' is required.")]
    [InlineData("metadata", "The parameter 'metadata' is required.")]
    public void Parameter_Required_Message_UsesParameterName(string parameter, string expected)
    {
        MetadataConstant.Parameter.Required.Message(parameter).Should().Be(expected);
    }
}
