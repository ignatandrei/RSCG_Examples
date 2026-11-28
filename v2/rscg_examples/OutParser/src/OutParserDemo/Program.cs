using OutParsing;

OutParser.Parse("I selected 69", "I selected {value}", out int value);
Console.WriteLine($"Selected: {value}");

OutParser.Parse("1,2,3", "{numbers:,}", out List<int> numbers);
Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

foreach (string input in new[] { "x = 5", "x = invalid" })
{
    if (OutParser.TryParse(input, "x = {x}", out int x))
        Console.WriteLine($"Parsed: {x}");
    else
        Console.WriteLine($"Could not parse: {input}");
}
