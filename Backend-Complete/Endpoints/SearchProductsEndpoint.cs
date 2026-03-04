namespace Interview.Challenge.Endpoints
{
    using FastEndpoints;
    using Interview.Challenge.Models.Request;
    using Interview.Challenge.Models.Response;
    using Microsoft.AspNetCore.Http.HttpResults;

    /// <summary>
    /// Endpoint for searching and filtering products
    /// COMPLETE IMPLEMENTATION - For frontend-only interviews
    /// </summary>
    public class SearchProductsEndpoint : Endpoint<SearchProductsRequest, Results<Ok<SearchProductsResponse>, ProblemHttpResult>>
    {
        public override void Configure()
        {
            Post("/api/products/search");
            AllowAnonymous();
            Summary(s => s.Description = "Search and filter products by name and status");
            Description(d => d
                .Produces<SearchProductsResponse>(200, "application/json")
                .ProducesProblem(400)
                .ProducesProblem(500)
            );
        }

        public override async Task<Results<Ok<SearchProductsResponse>, ProblemHttpResult>> ExecuteAsync(
            SearchProductsRequest request,
            CancellationToken ct)
        {
            try
            {
                // Get all mock products
                var allProducts = MockData.GetMockProducts();

                // Filter by search term (case-insensitive, contains in name)
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    allProducts = allProducts.Where(p =>
                        p.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                // Filter by status (exact match, case-insensitive)
                if (!string.IsNullOrEmpty(request.Status))
                {
                    allProducts = allProducts.Where(p =>
                        p.Status.Equals(request.Status, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                // Get total count before pagination
                var totalCount = allProducts.Count;

                // Apply pagination
                var pageNumber = request.PageNumber ?? 1;
                var pageSize = request.PageSize ?? 10;
                var skip = (pageNumber - 1) * pageSize;

                var paginatedProducts = allProducts
                    .Skip(skip)
                    .Take(pageSize)
                    .ToList();

                // Build response
                var response = new SearchProductsResponse
                {
                    Products = paginatedProducts,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };

                return TypedResults.Ok(response);
            }
            catch (Exception ex)
            {
                return TypedResults.Problem(
                    title: "Error searching products",
                    detail: ex.Message,
                    statusCode: 500
                );
            }
        }
    }
}
