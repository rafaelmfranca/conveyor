using Api.Endpoints;

namespace Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication MapApiEndpoints(this WebApplication webApplication)
    {
        var apiGroup = webApplication.MapGroup("/api");
        
        apiGroup.MapGroup("/jobs")
            .WithTags("Jobs")
            .MapJobEndpoints();
        
        return webApplication;
    }
}