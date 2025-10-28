using GourmetItinerary.Domain;

namespace GourmetItinerary.Application.Contracts.Infrastructure;

public interface IPlacesService
{
    Task<EnrichmentData> GetPlaceDetailsAsync(string restaurantName, string destination);
}