public class OutDoorGathering : Event
{
    private string _weatherForecast; 

    public OutDoorGathering(string weatherForecast, string eventTitle, string description, string date, string time, Address address) 
        : base(eventTitle, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public override string GetFullDetails()
    {
        return $"Outdoor Gathering\n{GetStandardDetails()}\nWeather : {_weatherForecast}";
    }

    public override string GetShortDescription()
    {
        return $"Outdoor Gathering: {GetTitle()} on {GetDate()}";
    }

}