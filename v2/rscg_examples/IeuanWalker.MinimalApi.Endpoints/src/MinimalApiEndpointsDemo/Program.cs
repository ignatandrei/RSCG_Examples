using IeuanWalker.MinimalApi.Endpoints;
using MinimalApiEndpointsDemo;

var builder = WebApplication.CreateBuilder(args);
builder.AddEndpoints();

var app = builder.Build();
app.MapEndpoints();
app.Run();
