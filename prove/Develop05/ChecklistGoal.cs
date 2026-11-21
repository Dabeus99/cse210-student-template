class CheckListGoal: BaseGoal
{

    private int _numberOfCompletions;
    private int _maxGoal;
    private int _bonusPoint;

    public CheckListGoal(string name, string description, int points, int maxGoal, int bonusPoint, int numberOfCompletions = 0)
        : base(name, description, points, numberOfCompletions >= maxGoal)
    {
        _numberOfCompletions = numberOfCompletions;
        _maxGoal = maxGoal;
        _bonusPoint = bonusPoint;
    }

    public CheckListGoal() : base()
    {
        Console.Write("How many times does this goal need to be accomplished for a bonus? ");
        _maxGoal = int.Parse(Console.ReadLine());

        Console.Write("What is the bonus for accomplishing it that many times? ");
        _bonusPoint = int.Parse(Console.ReadLine());
    }
    
    public override int RecordEvent()
    {

        if (IsComplete())
        {
            return 0;
        }

        _numberOfCompletions++;
        int earned = GetPoints();

        if (_numberOfCompletions >= _maxGoal)
        {
            MarkComplete();
            earned += _bonusPoint;
        }

        return earned;

    }

    public override string GetConsoleString()
    {
        return $"{base.GetConsoleString()} Completed {_numberOfCompletions}/{_maxGoal} times";
    }
    public override string GetFileSystemString()
    {
        return $"checklist|{base.GetFileSystemString()}|{_numberOfCompletions}|{_maxGoal}|{_bonusPoint}";
    }
}