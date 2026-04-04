using TrainBooking.Api.DTOs.Auth;

namespace TrainBooking.Api.Services.Interfaces;

public interface IAuthService : IDisposable
{
    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task RegisterAsync(RegisterRequest request);
}
