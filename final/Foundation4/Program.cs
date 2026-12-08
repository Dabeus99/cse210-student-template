using System;

class Program
{
    static void Main(string[] args)
    {
    
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running(new DateTime(2022, 11, 3), 30, 3.0));
        activities.Add(new Bicycle(12.0, new DateTime(2022, 11, 4), 30));
        activities.Add(new Swimming(20, new DateTime(2022, 11, 5), 30));


        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}