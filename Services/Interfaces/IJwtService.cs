namespace TrainBooking.Api.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}