using IfItQuacks;

var greeter = new Greeter();

Console.WriteLine(greeter.Greet(new Person(), new Mallard()));
Console.WriteLine(greeter.Greet(new { Name = "Andrei" }, new Mallard()));

public interface INamed
{
    string Name { get; }
}

public sealed class Person
{
    public string Name => "Ignat";
}

public sealed class Mallard
{
    public string Name => "Donald";
}

public partial class Greeter
{
    [DuckTyped]
    public string Greet(INamed first, INamed second) =>
        $"{first.Name} and {second.Name}";
}
