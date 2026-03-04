namespace Interview.Challenge.Endpoints
{
    using FastEndpoints;
    using Interview.Challenge;
    using Microsoft.AspNetCore.Http.HttpResults;

    /// <summary>
    /// Simple health check endpoint to verify API is running
    /// </summary>
    public class HealthCheckEndpoint : EndpointWithoutRequest<Ok<string>>
    {
        public override void Configure()
        {
            Get("/api/health");
            AllowAnonymous();
            Summary(s => s.Description = "Health check endpoint");
        }

        public override async Task<Ok<string>> ExecuteAsync(CancellationToken ct)
        {
            return TypedResults.Ok("Product Search API is running! ✅");
        }
    }
}
