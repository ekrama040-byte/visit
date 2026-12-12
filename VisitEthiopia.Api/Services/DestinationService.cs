using VisitEthiopia.Api.Data;
using VisitEthiopia.Api.Dtos;
using VisitEthiopia.Api.Models;

namespace VisitEthiopia.Api.Services;

public class DestinationService : IDestinationService
{
    private static readonly object _lock = new();
    private static readonly List<Destination> _destinations = DestinationSeed.GetDestinations();

    public IReadOnlyList<MapFlagDto> GetAllFlags(string? region = null)
    {
        lock (_lock)
        {
            var query = _destinations.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(region))
            {
                query = query.Where(d => d.Region.Equals(region.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.Select(d => new MapFlagDto(
                d.Id,
                d.Name,
                d.Region,
                d.Latitude,
                d.Longitude,
                d.ShortTagline,
                d.ThumbnailUrl,
                d.Reviews.Count == 0 ? 0.0 : Math.Round(d.Reviews.Average(r => r.Rating), 1),
                d.Reviews.Count
            )).ToList();
        }
    }

    public DestinationDetailDto? GetDetail(int id)
    {
        lock (_lock)
        {
            var d = _destinations.FirstOrDefault(x => x.Id == id);
            if (d is null) return null;

            return new DestinationDetailDto(
                d.Id,
                d.Name,
                d.Region,
                d.CityOrTown,
                d.Latitude,
                d.Longitude,
                d.Description,
                d.BestSeason,
                d.Reviews.Count == 0 ? 0.0 : Math.Round(d.Reviews.Average(r => r.Rating), 1),
                d.Reviews.Count,
                d.AiSummary,
                d.Photos.Select(p => new DestinationPhotoDto(p.Id, p.Url, p.Caption)).ToList(),
                d.Reviews
                    .OrderByDescending(r => r.CreatedAtUtc)
                    .Take(20)
                    .Select(r => new ReviewDto(r.Id, r.VisitorName, r.Rating, r.Comment, r.CreatedAtUtc))
                    .ToList()
            );
        }
    }

    public Destination? GetEntity(int id)
    {
        lock (_lock)
        {
            return _destinations.FirstOrDefault(x => x.Id == id);
        }
    }
}