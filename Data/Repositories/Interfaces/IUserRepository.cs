namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface IUserRepository : IDisposable
{
    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);
}
