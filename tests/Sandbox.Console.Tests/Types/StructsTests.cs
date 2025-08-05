using Sandbox.Console.Types;

namespace Sandbox.Console.Tests.Types;


public class StructsTests
{
    [Fact]
    public void Equals_When_Have_Same_Values()
    {
        GeoPoint pointA = new(1.0, 2.0);
        GeoPoint pointB = new(1.0, 2.0);

        Assert.True(
            pointA.Equals(pointB),
            "Structs should be equal when they have the same values.");
    }

    [Fact]
    public void Equals_When_Have_Same_Copied_Values()
    {
        GeoPoint pointA = new(1.0, 2.0);
        GeoPoint pointB = pointA;

        Assert.True(
            pointA.Equals(pointB),
            "Structs should be equal when they have the same values.");
    }

    [Fact]
    public void Primary_Constructor_Params_Are_Stored()
    {
        // Arrange
        double magnitude = 1.0;
        double direction = 2.0;
        Distance distanceA = new(magnitude, direction);

        // Act
        var expectedMagnitude = distanceA.GetMagnitude();
        var expectedDirection = distanceA.GetDirection();

        // Assert
        Assert.True(magnitude.Equals(expectedMagnitude));
        Assert.True(direction.Equals(expectedDirection));
    }

    [Fact]
    public void Equals_When_Have_Same_Modified_Values()
    {
        Distance pointA = new(1.0, 2.0);
        Distance pointB = new(1.0, 1.0);
        pointB.Translate(0.0, 1.0);

        Assert.True(
            pointA.Equals(pointB),
            "Structs should be equal when they have the same values.");
    }
}