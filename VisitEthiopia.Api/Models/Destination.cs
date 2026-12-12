namespace VisitEthiopia.Api.Models;

public enum UserRole
{
    Visitor,
    BusinessOwner,
    Admin
}

public enum ReviewSentiment
{
    Positive,
    Mixed,
    Negative,
    Unavailable
}

public record AiReviewSummary(
    ReviewSentiment OverallSentiment,
    string Summary,
    List<string> Highlights,
    List<string> WatchOuts,
    DateTime UpdatedAtUtc
);

public class DestinationPhoto
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
}

public class Review
{
    public int Id { get; set; }
    public int DestinationId { get; set; }
    public int VisitorId { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class Destination
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string CityOrTown { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ShortTagline { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BestSeason { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public List<DestinationPhoto> Photos { get; set; } = [];
    public List<Review> Reviews { get; set; } = [];
    public AiReviewSummary? AiSummary { get; set; }
    public string? ReviewsHash { get; set; }
}