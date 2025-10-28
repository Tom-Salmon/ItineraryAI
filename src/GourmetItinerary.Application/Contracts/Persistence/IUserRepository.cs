using GourmetItinerary.Domain;

namespace GourmetItinerary.Application.Contracts.Persistence;

public interface IUserRepository
{
    Task<User> GetUserByEmailAsync(string email);
    Task AddAsync(User user);
}