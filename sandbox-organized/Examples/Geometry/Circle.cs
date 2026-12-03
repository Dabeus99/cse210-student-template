namespace Sandbox.Examples.Geometry;

public class Circle
{
    private double _radius;

    public Circle(double radius)
    {
        if (radius < 0)
        {
            throw new ArgumentException("The radius cannot be negative.", nameof(radius));
        }

        _radius = radius;
    }

    public double GetRadius() => _radius;

    public void SetRadius(double radius)
    {
        if (radius < 0)
        {
            throw new ArgumentException("The radius cannot be negative.", nameof(radius));
        }

        _radius = radius;
    }

    public double GetArea() => Math.PI * _radius * _radius;
}
