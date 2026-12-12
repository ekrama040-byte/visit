using VisitEthiopia.Api.Data;
using VisitEthiopia.Api.Dtos;
using VisitEthiopia.Api.Models;

namespace VisitEthiopia.Api.Services;

public interface IDestinationService
{
    IReadOnlyList<MapFlagDto> GetAllFlags(string? region = null);
    DestinationDetailDto? GetDetail(int id);
    Destination? GetEntity(int id);
}