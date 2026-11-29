using FinTrack.API.Data;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<int> CreateAsync(string fullName, string email, string passwordHash, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(int userId, CancellationToken ct);
    Task<List<User>> GetAllUserAsync(CancellationToken ct);
}

public class UserRepository : IUserRepository
{
    private readonly IDbExecutor _db;
    public UserRepository(IDbExecutor db) => _db = db;

    private const string Columns = "user_id, full_name, email, password_hash, created_at, is_active";

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM users WHERE LOWER(email) = LOWER(@Email))", new { Email = email }, ct);

    public async Task<int> CreateAsync(string fullName, string email, string passwordHash, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO users (full_name, email, password_hash)
              VALUES (@FullName, @Email, @PasswordHash) RETURNING user_id",
            new { FullName = fullName, Email = email, PasswordHash = passwordHash }, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<User>(
            $"SELECT {Columns} FROM users WHERE LOWER(email) = LOWER(@Email)", new { Email = email }, ct);

    public Task<User?> GetByIdAsync(int userId, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<User>(
            $"SELECT {Columns} FROM users WHERE user_id = @UserId", new { UserId = userId }, ct);

    public async Task<List<User>> GetAllUserAsync(CancellationToken ct)
    {
        var obj = await _db.QueryAsync<User>(
            $"select {Columns} From users",null,ct);
        return obj;
    }
}
