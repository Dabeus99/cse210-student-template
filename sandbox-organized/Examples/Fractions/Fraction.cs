namespace Sandbox.Examples.Fractions;

public class Fraction
{
    private int _top;
    private int _bottom;

    public Fraction()
    {
        _top = 1;
        _bottom = 1;
    }

    public Fraction(int wholeNumber)
    {
        _top = wholeNumber;
        _bottom = 1;
    }

    public Fraction(int top, int bottom)
    {
        if (bottom == 0)
        {
            throw new ArgumentException("The denominator cannot be zero.", nameof(bottom));
        }

        _top = top;
        _bottom = bottom;
    }

    public int GetTop() => _top;

    public void SetTop(int top) => _top = top;

    public int GetBottom() => _bottom;

    public void SetBottom(int bottom)
    {
        if (bottom == 0)
        {
            throw new ArgumentException("The denominator cannot be zero.", nameof(bottom));
        }

        _bottom = bottom;
    }

    public string DisplayFraction() => $"Your fraction is: {_top}/{_bottom}";

    public string DisplayDecimal() => $"Your decimal is: {(double)_top / _bottom}";
}
