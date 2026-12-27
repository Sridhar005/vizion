using VizionIQ.SharedKernel.Domain.Exceptions;

namespace VizionIQ.SharedKernel.UnitTests.Domain.Exceptions;

public sealed class DomainExceptionTests
{
    [Fact]
    public void Constructor_WithValidCodeAndMessage_ShouldSetProperties()
    {
        var exception = new DomainException(
            "CAMERA_ALREADY_REGISTERED",
            "Camera is already registered.");

        Assert.Equal("CAMERA_ALREADY_REGISTERED", exception.ErrorCode);
        Assert.Equal("Camera is already registered.", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidErrorCode_ShouldThrow(
    string? errorCode)
    {
        var exception = Record.Exception(
            () => new DomainException(
                errorCode!,
                "Valid message"));

        Assert.NotNull(exception);
        Assert.IsAssignableFrom<ArgumentException>(exception);
    }


    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidMessage_ShouldThrow(
    string? message)
    {
        var exception = Record.Exception(
            () => new DomainException(
                "VALID_CODE",
                message!));

        Assert.NotNull(exception);
        Assert.IsAssignableFrom<ArgumentException>(exception);
    }

    [Fact]
    public void Constructor_WithInnerException_ShouldPreserveInnerException()
    {
        var innerException = new InvalidOperationException(
            "Database operation failed.");

        var exception = new DomainException(
            "CAMERA_OPERATION_FAILED",
            "Camera operation failed.",
            innerException);

        Assert.Same(innerException, exception.InnerException);
        Assert.Equal("CAMERA_OPERATION_FAILED", exception.ErrorCode);
        Assert.Equal("Camera operation failed.", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullInnerException_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(
            () => new DomainException(
                "VALID_CODE",
                "Valid message",
                null!));
    }

    [Fact]
    public void DomainException_ShouldInheritFromException()
    {
        var exception = new DomainException(
            "DOMAIN_ERROR",
            "A domain rule was violated.");

        Assert.IsAssignableFrom<Exception>(exception);
    }
}