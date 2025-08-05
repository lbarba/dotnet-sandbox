using Sandbox.Console.Types;

namespace Sandbox.Console.Tests.Types;
public class RecordsTests
{
    [Fact]
    public void Are_Equals_When_Have_Same_Values()
    {
        Request requestA = new("GET", "/persons");
        Request requestB = new("GET", "/persons");

        Assert.True(requestA.Equals(requestB), "Records should be equal when they have the same values.");
    }

    [Fact]
    public void Are_Equals_When_Have_Same_Reference()
    {
        Request requestA = new("GET", "/persons");
        Request requestB = requestA;

        Assert.True(requestA.Equals(requestB), "Records should be equal when they have the same reference.");
    }
}
