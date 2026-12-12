using VisitEthiopia.Api.Models;

namespace VisitEthiopia.Api.Dtos;

public record MapFlagDto(
    int Id,
    string Name,
    string Region,
    double Latitude,
    double Longitude,
    string ShortTagline,
    string ThumbnailUrl,
    double AverageRating,
    int ReviewCount
);

public record DestinationPhotoDto(
    int Id,
    string Url,
    string Caption
);

public record ReviewDto(
    int Id,
    string VisitorName,
    int Rating,
    string Comment,
    DateTime CreatedAtUtc
);

public record DestinationDetailDto(
    int Id,
    string Name,
    string Region,
    string CityOrTown,
    double Latitude,
    double Longitude,
    string Description,
    string BestSeason,
    double AverageRating,
    int ReviewCount,
    AiReviewSummary? AiReviewSummary,
    List<DestinationPhotoDto> Photos,
    List<ReviewDto> RecentReviews
);