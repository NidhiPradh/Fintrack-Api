using FinTrack.API.Common;
using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.IService;
using FinTrack.API.Models;
using FinTrack.API.Repositories;

namespace FinTrack.API.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct);
    Task LogoutAsync(int userId, string refreshToken, CancellationToken ct);
    //Task<List<User>> GetAllUsersAsync(CancellationToken ct);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ITokenService _tokens;
    private readonly IUnitOfWork _uow;
    private readonly IFileStorageService _fileStorage;

    public AuthService(IUserRepository users, IRefreshTokenRepository refreshTokens, ITokenService tokens, IFileStorageService fileStorage,IUnitOfWork uow)
    {
        _users = users; 
        _refreshTokens = refreshTokens;
        _tokens = tokens; 
        _uow = uow;
        _fileStorage = fileStorage;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        try 
        {
            string? imagePath = null;
            if (request.ProfileImage is { Length: > 0 })
                imagePath = await _fileStorage.SaveProfileImageAsync(request.ProfileImage, ct);
            var email = request.Email.Trim().ToLowerInvariant();
            int stateId = request.StateId;
            int countryId = request.CountryId;
            int districtId = request.DistrictId;

            if (await _users.EmailExistsAsync(email, ct))
                throw new ConflictException("Email is already registered.");

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);   // never store plain text
            var profileImagePath = imagePath;      // new
            var userId = await _users.CreateAsync(request.FullName.Trim(), email, hash, stateId, countryId, districtId, profileImagePath, ct);
            var user = (await _users.GetByIdAsync(userId, ct))!;
            return await IssueTokensAsync(user, ct);
        }
        catch(Exception ex)
        { 
            return ex.Message != null ? throw new Exception(ex.Message) : throw new Exception("An error occurred during registration.");
        }

    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(request.Email.Trim(), ct);

        // Same message for unknown email and wrong password (no account enumeration)
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAppException("This account is inactive.");

        return await IssueTokensAsync(user, ct);
    }

    public Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct) =>
        _uow.ExecuteInTransactionAsync(async () =>
        {
            var hash = _tokens.HashToken(refreshToken);
            var stored = await _refreshTokens.GetActiveByHashForUpdateAsync(hash, Clock.UtcNow, ct)
                         ?? throw new UnauthorizedAppException("Refresh token is invalid, expired or revoked.");

            var user = await _users.GetByIdAsync(stored.UserId, ct);
            if (user is null || !user.IsActive)
                throw new UnauthorizedAppException("This account is inactive.");

            // Rotation: the used token is revoked and a new one is issued
            await _refreshTokens.RevokeAsync(stored.RefreshTokenId, Clock.UtcNow, ct);
            return await IssueTokensAsync(user, ct);
        }, ct);

    public async Task LogoutAsync(int userId, string refreshToken, CancellationToken ct) =>
        await _refreshTokens.RevokeByHashAsync(userId, _tokens.HashToken(refreshToken), Clock.UtcNow, ct);

    private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken ct)
    {
        var access = _tokens.CreateAccessToken(user);
        var refresh = _tokens.CreateRefreshToken();

        await _refreshTokens.CreateAsync(
            user.UserId, refresh.Hash, DateTime.SpecifyKind(refresh.ExpiresAtUtc, DateTimeKind.Unspecified), ct);

        return new AuthResponse
        {
            AccessToken = access.Token,
            AccessTokenExpiresAtUtc = access.ExpiresAtUtc,
            RefreshToken = refresh.Token,
            RefreshTokenExpiresAtUtc = refresh.ExpiresAtUtc,
            User = new UserInfo { UserId = user.UserId, FullName = user.FullName, Email = user.Email }
        };
    }

    
}
