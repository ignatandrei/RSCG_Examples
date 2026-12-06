using H.IpcGenerators;
using H.Pipes;

namespace H.IpcDemo;

public sealed class Measurement
{
    public int X { get; set; }
    public int Y { get; set; }
    public double Temperature { get; set; }
}

public interface IActionService
{
    Task SendText(string text);
    Task<Measurement> GetMeasurement();
}

[IpcServer]
public partial class ActionService : IActionService
{
    public string LastText { get; private set; } = "";

    public Task SendText(string text)
    {
        LastText = text;
        return Task.CompletedTask;
    }

    public Task<Measurement> GetMeasurement()
    {
        return Task.FromResult(
            new Measurement { X = 10, Y = 20, Temperature = 25.5 });
    }
}

[IpcClient]
public partial class ActionServiceClient : IActionService
{
}

public static class Program
{
    public static async Task Main()
    {
        const string serverName = "IgnatAndsrei";

        await using var server = new PipeServer<string>(serverName);
        var service = new ActionService();
        service.Initialize(server);
        await server.StartAsync();

        await using var client = new PipeClient<string>(serverName);
        var clientService = new ActionServiceClient();
        clientService.Initialize(client);
        await client.ConnectAsync();

        await clientService.SendText("Hello from H.Ipc");
        await Task.Delay(100);
        Console.WriteLine($"Server received: {service.LastText}");

        var measurement = await clientService.GetMeasurement();
        Console.WriteLine(
            $"Measurement: X={measurement.X}, Y={measurement.Y}, Temperature={measurement.Temperature}");
    }
}
