using VoloGen;

var temperature = Temperature.Parse("36.6");
Console.WriteLine($"Temperature: {temperature}");

var boiling = Temperature.Parse("100".AsSpan());
Console.WriteLine($"Boiling: {boiling}");

if (Temperature.TryParse("-40", out var cold))
{
    Console.WriteLine($"Cold: {cold}");
}

if (!Temperature.TryParse("not-a-number", out _))
{
    Console.WriteLine("not-a-number: invalid");
}

[AutoParsable]
public readonly partial struct Temperature : IParsable<Temperature>, ISpanParsable<Temperature>
{
    public Temperature(double celsius)
    {
        Celsius = celsius;
    }

    public double Celsius { get; }

    public static bool TryParse(ReadOnlySpan<char> text, IFormatProvider? provider, out Temperature result)
    {
        if (double.TryParse(text, provider, out var value))
        {
            result = new Temperature(value);
            return true;
        }

        result = default;
        return false;
    }

    public override string ToString() => $"{Celsius:F1} deg C";
}
