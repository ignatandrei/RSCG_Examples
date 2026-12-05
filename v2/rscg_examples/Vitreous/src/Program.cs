using Microsoft.Extensions.DependencyInjection;
using Vitreous;
using Vitreous.Abstractions;

var services = new ServiceCollection();
services.AddVitreousHandlers();

using var provider = services.BuildServiceProvider();
var sender = provider.GetRequiredService<ISender>();

var result = await sender.Send(new CreateOrderCommand("Ada Lovelace"));
Console.WriteLine(result.Match(
    id => $"Created order {id}",
    error => $"{error.Code}: {error.Message}"));
