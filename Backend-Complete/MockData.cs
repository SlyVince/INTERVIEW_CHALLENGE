namespace Interview.Challenge
{
    using Interview.Challenge.Models.Response;

    /// <summary>
    /// Mock data for testing - simulates database results
    /// </summary>
    public static class MockData
    {
        public static List<ProductSummary> GetMockProducts()
        {
            return new List<ProductSummary>
            {
                new ProductSummary
                {
                    Id = "PRD001",
                    Name = "Wireless Keyboard",
                    Description = "Ergonomic wireless keyboard with backlight",
                    Status = "Available",
                    Manufacturer = "TechCorp",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD002",
                    Name = "Office Chair Pro",
                    Description = "Adjustable ergonomic office chair",
                    Status = "Available",
                    Manufacturer = "ComfortSeating",
                    Category = "Furniture"
                },
                new ProductSummary
                {
                    Id = "PRD003",
                    Name = "Smart Watch",
                    Description = "Fitness tracker with heart rate monitor",
                    Status = "Discontinued",
                    Manufacturer = "WearTech",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD004",
                    Name = "Desk Lamp LED",
                    Description = "Adjustable LED desk lamp with USB port",
                    Status = "Available",
                    Manufacturer = "BrightLight Co",
                    Category = "Lighting"
                },
                new ProductSummary
                {
                    Id = "PRD005",
                    Name = "Laptop Stand",
                    Description = "Aluminum laptop stand with cooling",
                    Status = "Coming Soon",
                    Manufacturer = "ErgoTech",
                    Category = "Accessories"
                },
                new ProductSummary
                {
                    Id = "PRD006",
                    Name = "Wireless Mouse",
                    Description = "Precision wireless mouse with ergonomic design",
                    Status = "Available",
                    Manufacturer = "TechCorp",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD007",
                    Name = "Monitor 27 inch",
                    Description = "4K UHD monitor with HDR support",
                    Status = "Available",
                    Manufacturer = "DisplayPro",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD008",
                    Name = "Desk Organizer",
                    Description = "Wooden desk organizer with multiple compartments",
                    Status = "Discontinued",
                    Manufacturer = "OfficePlus",
                    Category = "Accessories"
                },
                new ProductSummary
                {
                    Id = "PRD009",
                    Name = "Webcam HD",
                    Description = "1080p HD webcam with built-in microphone",
                    Status = "Available",
                    Manufacturer = "VideoStream",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD010",
                    Name = "Standing Desk",
                    Description = "Electric height-adjustable standing desk",
                    Status = "Coming Soon",
                    Manufacturer = "ErgoTech",
                    Category = "Furniture"
                },
                new ProductSummary
                {
                    Id = "PRD011",
                    Name = "Noise Cancelling Headphones",
                    Description = "Premium noise cancelling over-ear headphones",
                    Status = "Available",
                    Manufacturer = "AudioMax",
                    Category = "Electronics"
                },
                new ProductSummary
                {
                    Id = "PRD012",
                    Name = "Cable Management Kit",
                    Description = "Complete cable management solution for desks",
                    Status = "Available",
                    Manufacturer = "OfficePlus",
                    Category = "Accessories"
                }
            };
        }
    }
}
