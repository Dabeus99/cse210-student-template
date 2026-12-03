namespace Sandbox.Examples.People;

public class Police : Person
{
    private readonly string _weapons;

    public Police(string firstName, string lastName, int age, double weight, string weapons)
        : base(firstName, lastName, age, weight)
    {
        _weapons = weapons;
    }

    public override string GetPersonInformation()
    {
        return $"Police - Equipment: {_weapons}; {base.GetPersonInformation()}";
    }

    public override double GetSalary() => 555000;
}
