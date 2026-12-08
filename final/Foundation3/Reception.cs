public class Reception : Event
{
    private string _rsvpEmail;

   public Reception(string rsvpEmail , string eventTitle, string description, string date, string time, Address address)
    : base(eventTitle, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }



    public override string GetFullDetails()
    {
        return $"Reception\n{GetStandardDetails()}\nRSVP Email: {_rsvpEmail}";
    }

    public override string GetShortDescription()
    {
        return $"Lecture: {GetTitle()} on {GetDate()}";
    }

}