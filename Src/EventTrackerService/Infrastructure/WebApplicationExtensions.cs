using System.Reflection.PortableExecutable;

namespace EventTrackerService.Infrastructure;

public static class WebApplicationExtensions
{
    public static WebApplication UseDevTools(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();
        
        return app;
    }

    public static WebApplication UseAppPipeline(this WebApplication app)
    {
        app.UseHttpsRedirection();

        return app;
    }
}
