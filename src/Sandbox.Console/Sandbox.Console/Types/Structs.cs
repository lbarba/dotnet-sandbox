namespace Sandbox.Console.Types;

// Primary constructor syntax is supported in structs in C# 12.
public struct Distance(double magnitude, double direction)
{
    public readonly double GetMagnitude()
    {
        // Primary constructor parameters are stored by default.
        return magnitude;
    }

    public readonly double GetDirection()
    {
        // Although might not be stored if they are not used.
        return direction;
    }

    public void Translate(double deltaMagnitude, double deltaDirection)
    {
        // They can be updated if struct is mutable (not readonly).
        magnitude += deltaMagnitude;
        direction += deltaDirection;
    }
}

public readonly struct GeoPoint(double latitude, double longitude)
{
    public readonly double Latitude { get; } = latitude;

    public readonly double Longitude { get; } = longitude;
}