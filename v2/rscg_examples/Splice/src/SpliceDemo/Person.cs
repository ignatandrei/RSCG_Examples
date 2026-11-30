namespace SpliceDemo;

public class Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string FullName()
    {
        return $"{FirstName} {LastName}";
    }
}
