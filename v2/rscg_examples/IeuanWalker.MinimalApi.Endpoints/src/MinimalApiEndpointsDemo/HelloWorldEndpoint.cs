using IeuanWalker.MinimalApi.Endpoints;

namespace MinimalApiEndpointsDemo;

public sealed class HelloWorldEndpoint : IEndpointWithoutRequest<string>
{
    public static void Configure(RouteHandlerBuilder builder)
    {
        builder.Get("/hello").WithName("HelloWorld");
    }

    public Task<string> Handle(CancellationToken ct)
    {
        return Task.FromResult("Hello Ignat Andrei !");
    }
}
