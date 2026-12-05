using EventTrackerService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddPipelineServices()
    .AddDocServices()
    .AddAppServices();

builder.Build()
    .UseDevTools()
    .UsePipeline()
    .Run();
