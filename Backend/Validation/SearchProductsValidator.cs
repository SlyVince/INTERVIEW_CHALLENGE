namespace Interview.Challenge.Validation
{
    using FluentValidation;
    using Interview.Challenge.Models.Request;

    /// <summary>
    /// Validator for SearchProductsRequest
    /// TODO: Implement validation rules using FluentValidation
    /// 
    /// Requirements:
    /// - pageSize must be between 1 and 100
    /// - pageNumber must be greater than or equal to 1
    /// - status (if provided) must be one of: "Available", "Discontinued", "Coming Soon"
    /// - searchTerm (if provided) should have minimum length of 2
    /// </summary>
    public class SearchProductsValidator : AbstractValidator<SearchProductsRequest>
    {
        public SearchProductsValidator()
        {
            // TODO: Add validation rules here
            // Examples:
            // RuleFor(x => x.PageSize).InclusiveBetween(1, 100).When(x => x.PageSize.HasValue);
            // RuleFor(x => x.Status).Must(BeValidStatus).When(x => !string.IsNullOrEmpty(x.Status))
            //     .WithMessage("Status must be one of: Available, Discontinued, Coming Soon");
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
