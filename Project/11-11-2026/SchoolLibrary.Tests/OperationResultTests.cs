using SchoolLibrary.Services;

namespace SchoolLibrary.Tests;

public class OperationResultTests
{
    [Fact]
    public void OkCanBeCreatedWithoutExtraData()
    {
        var result = OperationResult.Ok();
        Assert.True(result.Success);
        Assert.Equal("", result.Message);
        Assert.Null(result.Id);
        Assert.Null(result.DueDate);
    }

    [Fact]
    public void FailPreservesTheReasonAndHasNoSavedData()
    {
        var result = OperationResult.Fail("No available copies.");
        Assert.False(result.Success);
        Assert.Equal("No available copies.", result.Message);
        Assert.Null(result.Id);
        Assert.Null(result.DueDate);
    }
}
