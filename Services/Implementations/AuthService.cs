public class AuthService : IAuthService, IDisposable
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;


    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            return new AuthResponse
            {
                Token = _jwtService.GenerateToken(user),
                Role = user.UserType.ToString(),
                Expiry = DateTime.UtcNow.AddHours(1)
            };
        }
        catch (UnauthorizedAccessException)
        {
            return new AuthResponse
            {
                Token = "",
                Role = null,
                Expiry = null
            };
        }
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            UserType = request.UserType,
            IsActive = true
        };

        await _userRepository.AddAsync(user);
    }
}
