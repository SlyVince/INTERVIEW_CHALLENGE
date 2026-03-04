#pragma warning disable CS8618

namespace Interview.Challenge.Models.Request
{
    using Newtonsoft.Json;

    /// <summary>
    /// Request model for searching products
    /// </summary>
    public class SearchProductsRequest
    {
        [JsonProperty("searchTerm")]
        public string? SearchTerm { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("pageNumber")]
        public int? PageNumber { get; set; }

        [JsonProperty("pageSize")]
        public int? PageSize { get; set; }
    }
}
