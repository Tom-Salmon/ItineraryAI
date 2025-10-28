using GourmetItinerary.Domain;

namespace GourmetItinerary.Application.Contracts.Persistence;

public interface IItineraryRepository
{
    Task AddAsync(Itinerary itinerary);

    Task<Itinerary> GetByIdAsync(string id);

    Task<List<Itinerary>> GetByUserIdAsync(string userId);

    Task DeleteAsync(string id);
}