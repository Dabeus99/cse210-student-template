using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Address address2 = new Address("456 Oak Ave", "Idaho Falls", "ID", "USA");
        Address address3 = new Address("789 Lake Rd", "Boise", "ID", "USA");        

        Lecture lecture = new Lecture("Dr. Smith", 150, "Intro to Astronomy", "A look at the night sky.", "March 5", "7:00 PM", address1);
        Reception reception = new Reception("thebossman@gmail.com", "Spring Banquet", "An evening of food and music", "April 12", "6:30 PM", address2);
        OutDoorGathering gathering = new OutDoorGathering("Sunny, 75°F", "Community Picnic", "Food, games, and music in the park.", "June 20", "12:00 PM", address3);


        List<Event> events = new List<Event>();
        events.Add(lecture);
        events.Add(reception);
        events.Add(gathering);

        foreach (Event e in events)
        {
            Console.WriteLine("Standard Details");
            Console.WriteLine(e.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("Full Details:");
            Console.WriteLine(e.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("Short Description:");
            Console.WriteLine(e.GetShortDescription());
            Console.WriteLine("----------------------");

        }
    }
}