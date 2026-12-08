using System.Runtime.CompilerServices;

public class Event
{
    private string _eventTitle;
    private string _description; 
    private string _date;
    private string _time; 
    private Address _address;  



    public Event(string eventTitle, string description, string date, string time, Address address)
    {
        _eventTitle = eventTitle;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

   public string GetStandardDetails()
{
    return $"{_eventTitle}\n{_description}\n{_date} at {_time}\n{_address.GetFullAddress()}";
}

public virtual string GetShortDescription()
    {
        return $"Event: {_eventTitle} on {_date}";
    }   

public virtual string GetFullDetails()
    {
        return GetStandardDetails();
    }


protected string GetTitle()
{
    return _eventTitle;
}

protected string GetDate()
{
    return _date;
}

}