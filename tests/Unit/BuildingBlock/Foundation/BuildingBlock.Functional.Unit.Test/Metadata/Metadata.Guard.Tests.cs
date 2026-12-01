namespace BuildingBlock.Functional.Unit.Test.Metadata;

using BuildingBlock.Functional.Metadata;

public sealed class MetadataGuardTests
{
    #region Key.Required

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void KeyRequired_WithInvalidKey_Throws(string? key)
    {
        Action act = () => MetadataGuard.Key.Required(key!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Fact]
    public void KeyRequired_WithValidKey_DoesNotThrow()
    {
        Action act = () => MetadataGuard.Key.Required("key");

        act.Should().NotThrow();
    }

    [Fact]
    public void KeyRequired_WithNullKey_ReportsKeyParameter()
    {
        Action act = () => MetadataGuard.Key.Required(null!);

        act.Should().Throw<ArgumentNullException>()
            .Which.ParamName.Should().Be("key");
    }

    #endregion

    #region Key.Length

    [Fact]
    public void KeyLength_WithNullKey_ThrowsKeyRequiredError()
    {
        Action act = () => MetadataGuard.Key.Length(null!);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.required*");
    }

    [Theory]
    [InlineData(256)]
    [InlineData(300)]
    public void KeyLength_WithTooLongKey_Throws(int length)
    {
        var key = new string('k', length);

        Action act = () => MetadataGuard.Key.Length(key);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.key.length*");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(255)]
    public void KeyLength_WithAllowedLength_DoesNotThrow(int length)
    {
        var key = new string('k', length);

        Action act = () => MetadataGuard.Key.Length(key);

        act.Should().NotThrow();
    }

    #endregion

    #region Value.Required

    [Fact]
    public void ValueRequired_WithNullAndRequired_Throws()
    {
        Action act = () => MetadataGuard.Value.Required(null, isRequired: true);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*metadata.value.required*");
    }

    [Fact]
    public void ValueRequired_WithNullAndNotRequired_DoesNotThrow()
    {
        Action act = () => MetadataGuard.Value.Required(null);

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("value")]
    public void ValueRequired_WithNonNullValue_DoesNotThrow(string value)
    {
        Action act = () => MetadataGuard.Value.Required(value, isRequired: true);

        act.Should().NotThrow();
    }

    #endregion

    #region Parameter.Required

    [Fact]
    public void ParameterRequired_WithNullAndRequired_ThrowsForNamedParameter()
    {
        Action act = () => MetadataGuard.Parameter.Required(null, "dictionary");

        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*metadata.dictionary.required*")
            .Which.ParamName.Should().Be("dictionary");
    }

    [Fact]
    public void ParameterRequired_WithNullAndNotRequired_DoesNotThrow()
    {
        Action act = () => MetadataGuard.Parameter.Required(null, "dictionary", isRequired: false);

        act.Should().NotThrow();
    }

    [Fact]
    public void ParameterRequired_WithNonNullValue_DoesNotThrow()
    {
        Action act = () => MetadataGuard.Parameter.Required("value", "dictionary");

        act.Should().NotThrow();
    }

    #endregion

    #region ErrorMessage

    [Fact]
    public void ErrorMessage_FormatsCodeAndMessage()
    {
        MetadataGuard.ErrorMessage("TEST_CODE", "Test message")
            .Should().Be("TEST_CODE: Test message");
    }

    #endregion
}
