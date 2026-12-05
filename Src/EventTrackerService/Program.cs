using EventTrackerService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDocServices()
    .AddAppServices();

builder.Build()
    .UseDevTools()
    .UseAppPipeline()
    .Run();
