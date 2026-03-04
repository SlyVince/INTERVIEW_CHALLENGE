namespace Interview.Challenge.Endpoints
{
    using FastEndpoints;
    using Interview.Challenge.Models.Request;
    using Interview.Challenge.Models.Response;
    using Microsoft.AspNetCore.Http.HttpResults;

    /// <summary>
    /// Endpoint for searching and filtering products
    /// TODO: Implement the endpoint following FastEndpoints pattern
    /// 
    /// Reference pattern from your codebase:
    /// - Inherit from Endpoint<TRequest, TResponse> or EndpointWithoutRequest
    /// - Implement Configure() method to set up route and settings
    /// - Implement ExecuteAsync() method with business logic
    /// - Use dependency injection for services (if needed)
    /// - Return typed results (Ok, Problem, etc.)
    /// </summary>
    public class SearchProductsEndpoint : Endpoint<SearchProductsRequest, Results<Ok<SearchProductsResponse>, ProblemHttpResult>>
    {
        // TODO: Add any dependencies via constructor injection
        // Example: private readonly ILogger<SearchProductsEndpoint> _logger;

        public SearchProductsEndpoint()
        {
            // Constructor - inject dependencies here
        }

        public override void Configure()
        {
            // TODO: Configure the endpoint
            // - Set HTTP method and route (Post/Get)
            // - Set authorization (AllowAnonymous for this challenge)
            // - Add summary and description for Swagger
            // - Define what responses are possible (200, 400, 500)

            // Example structure:
            // Post("/api/products/search");
            // AllowAnonymous();
            // Summary(s => s.Description = "Search and filter products");
        }

        public override async Task<Results<Ok<SearchProductsResponse>, ProblemHttpResult>> ExecuteAsync(
            SearchProductsRequest request, 
            CancellationToken ct)
        {
            // TODO: Implement the search logic
            // 1. Validate input (or rely on validator)
            // 2. Filter mock data based on search criteria
            // 3. Apply pagination
            // 4. Return results
            
            // For now, you can use mock data (see MockData.cs)
            // In real implementation, this would call a service/repository

            try
            {
                // TODO: Implement search logic here
                
                var response = new SearchProductsResponse
                {
                    Products = new List<ProductSummary>(),
                    TotalCount = 0,
                    PageNumber = 1, // request.PageNumber ?? 1,
                    PageSize = 10 // request.PageSize ?? 10
                };

                return TypedResults.Ok(response);
            }
            catch (Exception ex)
            {
                // TODO: Add proper error handling and logging
                return TypedResults.Problem(
                    title: "Error searching products",
                    detail: ex.Message,
                    statusCode: 500
                );
            }
        }
    }
}
