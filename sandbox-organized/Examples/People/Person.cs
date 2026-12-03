namespace Sandbox.Examples.People;

public abstract class Person
{
    private readonly string _firstName;
    private readonly string _lastName;
    private readonly int _age;
    private readonly double _weight;

    protected Person(string firstName, string lastName, int age, double weight)
    {
        _firstName = firstName;
        _lastName = lastName;
        _age = age;
        _weight = weight;
    }

    public virtual string GetPersonInformation()
    {
        return $"Name: {_firstName} {_lastName}, Age: {_age}, Weight: {_weight} pounds";
    }

    public abstract double GetSalary();
}
