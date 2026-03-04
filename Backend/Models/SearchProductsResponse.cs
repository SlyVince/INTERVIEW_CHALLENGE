#pragma warning disable CS8618

namespace Interview.Challenge.Models.Response
{
    using Newtonsoft.Json;

    /// <summary>
    /// Response model for product search results
    /// </summary>
    public class SearchProductsResponse
    {
        [JsonProperty("products")]
        public List<ProductSummary> Products { get; set; }

        [JsonProperty("totalCount")]
        public int TotalCount { get; set; }

        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; }

        [JsonProperty("pageSize")]
        public int PageSize { get; set; }
    }

    /// <summary>
    /// Product summary information
    /// </summary>
    public class ProductSummary
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("manufacturer")]
        public string Manufacturer { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }
    }
}
