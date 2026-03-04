namespace Interview.Challenge.Validation
{
    using FluentValidation;
    using Interview.Challenge.Models.Request;

    /// <summary>
    /// Validator for SearchProductsRequest
    /// </summary>
    public class SearchProductsValidator : AbstractValidator<SearchProductsRequest>
    {
        public SearchProductsValidator()
        {
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .When(x => x.PageSize.HasValue)
                .WithMessage("Page size must be between 1 and 100");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .When(x => x.PageNumber.HasValue)
                .WithMessage("Page number must be greater than or equal to 1");

            RuleFor(x => x.Status)
                .Must(BeValidStatus)
                .When(x => !string.IsNullOrEmpty(x.Status))
                .WithMessage("Status must be one of: Available, Discontinued, Coming Soon");

            RuleFor(x => x.SearchTerm)
                .MinimumLength(2)
                .When(x => !string.IsNullOrEmpty(x.SearchTerm))
                .WithMessage("Search term must be at least 2 characters");
        }

        private bool BeValidStatus(string? status)
        {
            if (string.IsNullOrEmpty(status))
                return true;

            var validStatuses = new[] { "Available", "Discontinued", "Coming Soon" };
            return validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);
        }
    }
}
