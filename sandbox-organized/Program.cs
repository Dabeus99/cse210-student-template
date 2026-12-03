using Sandbox.Examples.Fractions;
using Sandbox.Examples.Geometry;
using Sandbox.Examples.People;

Console.WriteLine("Sandbox practice examples");
Console.WriteLine();

var fraction = new Fraction(3, 4);
Console.WriteLine(fraction.DisplayFraction());
Console.WriteLine(fraction.DisplayDecimal());

var circle = new Circle(10);
Console.WriteLine($"Circle area: {circle.GetArea():F2}");

var people = new List<Person>
{
    new Doctor("Bob", "Doe", 30, 400, "Medical tools"),
    new Police("Gary", "Gooman", 61, 181, "Service equipment")
};

foreach (var person in people)
{
    Console.WriteLine(person.GetPersonInformation());
    Console.WriteLine($"Salary: {person.GetSalary():C}");
}
