using TrainBooking.Api.Data.Enums;

namespace TrainBooking.Api.DTOs.Auth;

public class RegisterRequest
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public UserType UserType { get; set; } = UserType.User; // Default
}
