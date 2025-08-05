namespace Sandbox.Console.Types;

public class Person(string fistName, string lastName)
{
    public string FirstName { get; } = fistName;

    public string LastName { get; } = lastName;
}


