

using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {

        Goals myGoals = new Goals();
        int choice = 0;

        while (choice !=6)
        {
            Console.WriteLine();
            myGoals.DisplayScore();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. Quit");
            Console.Write("Select a choice fomr the Menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice)) // 
            {
                choice = 0;
            }

            if (choice == 1)
            {
                myGoals.AddGoal();
            }
            else if (choice == 2)
            {
                myGoals.DisplayGoals();
            }
            else if (choice == 3)
            {
                myGoals.SaveGoals();
            }
            else if (choice == 4)
            {
                myGoals.LoadGoals();
            }
            else if (choice == 5)
            {
                myGoals.RecordEvent();
            }
            else if (choice !=6)
            {
                Console.WriteLine("Please eneter a number from 1 to 6.");
            }
        }


       
    }
}

