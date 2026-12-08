public class Bicycle : Activity
{
    private double _speed; 

    public Bicycle(double speed, DateTime date, int minutes )
        :base(date, minutes)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60 / _speed;
    }

    public override double GetDistance()
    {
        return _speed / 60 * GetMinutes();
    }
}