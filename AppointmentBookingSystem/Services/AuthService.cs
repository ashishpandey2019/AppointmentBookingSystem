using AppointmentBookingSystem.DTOs;
using AppointmentBookingSystem.Entities;
using AppointmentBookingSystem.Repositories;

namespace AppointmentBookingSystem.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<User?> RegisterAsync(RegisterRequest request);
        Task<User?> GetUserByIdAsync(int userId);
        Task<RefreshTokenResponse?> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutAsync(int userId);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            ITokenService tokenService,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(request.Email);
                if (user == null)
                {
                    _logger.LogWarning("Login attempt with non-existent email: {Email}", request.Email);
                    return null;
                }

                if (!user.IsActive)
                {
                    _logger.LogWarning("Login attempt with inactive user: {Email}", request.Email);
                    return null;
                }

                if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    _logger.LogWarning("Invalid password for user: {Email}", request.Email);
                    return null;
                }

                var (accessToken, refreshToken) = await _tokenService.GenerateTokenPairAsync(user, _refreshTokenRepository);
                var jwtExpirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "15");

                _logger.LogInformation("User logged in successfully: {Email}", user.Email);

                return new LoginResponse
                {
                    UserId = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role.ToString(),
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresIn = jwtExpirationMinutes * 60
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
                throw;
            }
        }

        public async Task<User?> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var existingUser = await _userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Registration attempt with existing email: {Email}", request.Email);
                    return null;
                }

                var user = new User
                {
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    FullName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    Role = request.Role,
                    IsActive = true
                };

                await _userRepository.AddAsync(user);
                _logger.LogInformation("User registered successfully: {Email}", user.Email);
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
                throw;
            }
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetByIdAsync(userId);
        }

        public async Task<RefreshTokenResponse?> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var token = await _refreshTokenRepository.GetValidTokenAsync(refreshToken);
                if (token == null || token.UserId == null)
                {
                    _logger.LogWarning("Invalid or expired refresh token attempted");
                    return null;
                }

                var user = await _userRepository.GetByIdAsync(token.UserId.Value);
                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning("User not found or inactive for refresh token");
                    return null;
                }

                // Revoke old token
                await _refreshTokenRepository.RevokeTokenAsync(token.Id);

                // Generate new token pair
                var tokens = await _tokenService.GenerateTokenPairAsync(user, _refreshTokenRepository);
                var jwtExpirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "15");

                _logger.LogInformation("Token refreshed for user: {UserId}", user.Id);

                return new RefreshTokenResponse
                {
                    AccessToken = tokens.Item1,
                    RefreshToken = tokens.Item2,
                    ExpiresIn = jwtExpirationMinutes * 60
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");
                throw;
            }
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            try
            {
                await _refreshTokenRepository.RevokeAllUserTokensAsync(userId);
                _logger.LogInformation("User logged out successfully: {UserId}", userId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout for user: {UserId}", userId);
                throw;
            }
        }
    }
}

