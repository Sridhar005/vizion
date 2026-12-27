using VizionIQ.SharedKernel.Common;

namespace VizionIQ.SharedKernel.UnitTests.Common;

public sealed class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_ShouldCreateFailedResult()
    {
        var error = new Error(
            "CAMERA_NOT_FOUND",
            "Camera was not found.");

        var result = Result.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void Failure_WithNullError_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(
            () => Result.Failure(null!));
    }

    [Fact]
    public void GenericSuccess_ShouldStoreValue()
    {
        var cameraId = Guid.NewGuid();

        var result = Result.Success(cameraId);

        Assert.True(result.IsSuccess);
        Assert.Equal(cameraId, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void GenericFailure_ShouldStoreError()
    {
        var error = new Error(
            "CAMERA_INVALID",
            "Camera configuration is invalid.");

        var result = Result.Failure<Guid>(error);

        Assert.True(result.IsFailure);
        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void GenericFailure_AccessingValue_ShouldThrow()
    {
        var result = Result.Failure<Guid>(
            new Error("CAMERA_ERROR", "Camera failed."));

        Assert.Throws<InvalidOperationException>(
            () => _ = result.Value);
    }

    [Fact]
    public void GenericSuccess_WithNullValue_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(
            () => Result.Success<string>(null!));
    }

    [Fact]
    public void GenericFailure_WithNullError_ShouldThrow()
    {
        Assert.Throws<ArgumentNullException>(
            () => Result.Failure<Guid>(null!));
    }

    [Fact]
    public void Error_WithValidValues_ShouldStoreProperties()
    {
        var error = new Error(
            "CAMERA_OFFLINE",
            "Camera is offline.");

        Assert.Equal("CAMERA_OFFLINE", error.Code);
        Assert.Equal("Camera is offline.", error.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Error_WithInvalidCode_ShouldThrow(string? code)
    {
        var exception = Record.Exception(
            () => new Error(code!, "Valid message"));

        Assert.NotNull(exception);
        Assert.IsAssignableFrom<ArgumentException>(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Error_WithInvalidMessage_ShouldThrow(string? message)
    {
        var exception = Record.Exception(
            () => new Error("VALID_CODE", message!));

        Assert.NotNull(exception);
        Assert.IsAssignableFrom<ArgumentException>(exception);
    }

    [Fact]
    public void Errors_WithSameValues_ShouldBeEqual()
    {
        var first = new Error(
            "CAMERA_ERROR",
            "Camera error.");

        var second = new Error(
            "CAMERA_ERROR",
            "Camera error.");

        Assert.Equal(first, second);
    }

    [Fact]
    public void GenericSuccess_WithIntegerZero_ShouldSucceed()
    {
        var result = Result.Success(0);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void GenericSuccess_WithEmptyGuid_ShouldSucceed()
    {
        var result = Result.Success(Guid.Empty);

        Assert.True(result.IsSuccess);
        Assert.Equal(Guid.Empty, result.Value);
    }

    [Fact]
    public void GenericSuccess_WithEmptyString_ShouldSucceed()
    {
        var result = Result.Success(string.Empty);

        Assert.True(result.IsSuccess);
        Assert.Equal(string.Empty, result.Value);
    }
}