

class Goals
{
    private List<BaseGoal> _goals = new List<BaseGoal>();

    private int _totalScore = 0;
    private string _fileName = "goal.txt";



public void AddGoal()
{
    Console.WriteLine("The types of goals are:");
    Console.WriteLine("  1. Simple Goal");
    Console.WriteLine("  2. Eternal Goal");
    Console.WriteLine("  3. Checklist Goal");
    Console.Write("Which type of goal would you like to create? ");
    string choice = Console.ReadLine();


    if (choice == "1")
    {
        _goals.Add(new SimpleGoal());
    }
    else if (choice == "2")
    {
        _goals.Add(new EternalGoal());
    }
    else if (choice == "3")
    {
        

        _goals.Add(new CheckListGoal());
    }
    else
    {
        Console.WriteLine("Invalid choice.");
    }
}

    

public void LoadGoals()
    {
        if (!File.Exists(_fileName))
        {
            Console.WriteLine("No Saved goals found.");
            return;
        }

        string[] lines = File.ReadAllLines(_fileName);
        _goals.Clear();
        _totalScore = int.Parse(lines[0]);

        for(int i=1; i<lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);
            bool status = bool.Parse(parts[4]);

            if(type == "simple")
            {
                _goals.Add(new SimpleGoal(name, description, points, status));
            }
            else if (type == "eternal")
            {
                 _goals.Add(new EternalGoal(name, description, points));
            }
            else if (type == "checklist")
            {
                int completions = int.Parse(parts[5]);
                int target = int.Parse(parts[6]);
                int bonus = int.Parse(parts[7]);
                _goals.Add(new CheckListGoal(name, description, points, target, bonus, completions));
            }
        }
    }

public void SaveGoals()
    {
        
        using (StreamWriter outputFile = new StreamWriter(_fileName))
    {
        outputFile.WriteLine(_totalScore);
        foreach(BaseGoal g in _goals)
        {
            outputFile.WriteLine(g.GetFileSystemString());
        }
    }
    Console.WriteLine("Goals saved.");
    } 
 

public void DisplayGoals()
    {
        int number = 1;
        foreach(BaseGoal goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.GetConsoleString()}");
            number++;
        }
    }

public void DisplayScore()
{
    Console.WriteLine($"You have {_totalScore} points. Level {GetLevel()}");
}


//study this
public void RecordEvent()
{
    DisplayGoals();
    Console.Write("Which goal did you accomplish? ");

    

    if (int.TryParse(Console.ReadLine(), out int number)
        && number >= 1 && number <= _goals.Count)
    {
        int earned = _goals[number - 1].RecordEvent();
        _totalScore += earned;
        Console.WriteLine($"Congratulations! You have earned {earned} points.");
    }
    else
    {
        Console.WriteLine("Invalid goal number.");
    }
}

private int GetLevel()
    {
        return _totalScore / 500 +1; 
    }

    

}