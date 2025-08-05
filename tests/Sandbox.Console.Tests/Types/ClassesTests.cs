using Sandbox.Console.Types;

namespace Sandbox.Console.Tests.Types;
public class ClassesTests
{
    [Fact]
    public void Are_Equals_When_Have_Same_Reference()
    {
        Person personA = new("Adam", "Smith");
        Person personB = personA;

        Assert.True(
            personA.Equals(personB),
            "Classes should be equal when they have the same reference.");
    }

    [Fact]
    public void Are_Not_Equals_Just_For_Having_Same_Values()
    {
        Person personA = new("Adam", "Smith");
        Person personB = new("Adam", "Smith");

        Assert.False(
            personA.Equals(personB),
            "Classes should not be equal when they have the different references, although they have the same values.");
    }
}
