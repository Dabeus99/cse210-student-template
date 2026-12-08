public class Swimming : Activity
{
    private int _laps;

    public Swimming(int laps, DateTime date, int minutes)
            : base(date, minutes)
    {
        _laps = laps;
    }



    public override double GetSpeed()
    {
        return GetDistance()/ GetMinutes() * 60;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }

    public override double GetDistance()
    {
        return _laps * 50/1000.0 * 0.62;
    }

}