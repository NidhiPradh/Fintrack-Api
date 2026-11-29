using FinTrack.API.Data;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface IRefreshTokenRepository
{
    Task CreateAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken ct);
    /// <summary>Row-locks the token so concurrent refresh calls cannot reuse it.</summary>
    Task<RefreshToken?> GetActiveByHashForUpdateAsync(string tokenHash, DateTime now, CancellationToken ct);
    Task RevokeAsync(int refreshTokenId, DateTime now, CancellationToken ct);
    Task<int> RevokeByHashAsync(int userId, string tokenHash, DateTime now, CancellationToken ct);
}

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly IDbExecutor _db;
    public RefreshTokenRepository(IDbExecutor db) => _db = db;

    public Task CreateAsync(int userId, string tokenHash, DateTime expiresAt, CancellationToken ct) =>
        _db.ExecuteAsync(
            "INSERT INTO refresh_tokens (user_id, token_hash, expires_at) VALUES (@UserId, @TokenHash, @ExpiresAt)",
            new { UserId = userId, TokenHash = tokenHash, ExpiresAt = expiresAt }, ct);

    public Task<RefreshToken?> GetActiveByHashForUpdateAsync(string tokenHash, DateTime now, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<RefreshToken>(
            @"SELECT refresh_token_id, user_id, token_hash, expires_at, created_at, revoked_at
              FROM refresh_tokens
              WHERE token_hash = @TokenHash AND revoked_at IS NULL AND expires_at > @Now
              FOR UPDATE",
            new { TokenHash = tokenHash, Now = now }, ct);

    public Task RevokeAsync(int refreshTokenId, DateTime now, CancellationToken ct) =>
        _db.ExecuteAsync("UPDATE refresh_tokens SET revoked_at = @Now WHERE refresh_token_id = @Id",
            new { Id = refreshTokenId, Now = now }, ct);

    public Task<int> RevokeByHashAsync(int userId, string tokenHash, DateTime now, CancellationToken ct) =>
        _db.ExecuteAsync(
            @"UPDATE refresh_tokens SET revoked_at = @Now
              WHERE user_id = @UserId AND token_hash = @TokenHash AND revoked_at IS NULL",
            new { UserId = userId, TokenHash = tokenHash, Now = now }, ct);
}
