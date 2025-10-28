using GourmetItinerary.Domain;

namespace GourmetItinerary.Application.Contracts.Infrastructure;
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}