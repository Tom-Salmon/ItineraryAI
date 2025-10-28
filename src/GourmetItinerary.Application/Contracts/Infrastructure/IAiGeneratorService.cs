using GourmetItinerary.Domain;

namespace GourmetItinerary.Application.Contracts.Infrastructure;

public interface IAiGeneratorService
{
    Task<GeneratedContent> GenerateItineraryAsync(RequestDetails requestDetails);
}