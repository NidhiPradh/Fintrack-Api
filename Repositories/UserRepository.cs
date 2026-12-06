using FinTrack.API.Data;
using FinTrack.API.Models;

namespace FinTrack.API.Repositories;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct);
    Task<int> CreateAsync(string fullName, string email, string passwordHash,int stateId,int countryId,int districtId,string profileImagePath, CancellationToken ct);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);
    Task<User?> GetByIdAsync(int userId, CancellationToken ct);
    Task<List<User>> GetAllUserAsync(CancellationToken ct);
    Task<List<Country>> GetAllCountriesAsync(CancellationToken ct);
    Task <List<State>> GetAllStatesAsync(int countryId, CancellationToken ct);
    Task<List<State>> GetStatesByCountryAsync(int countryId, CancellationToken ct);
    Task<List<District>> GetDistrictByStateIdAsync(int stateId, CancellationToken ct); 
    
}

public class UserRepository : IUserRepository
{
    private readonly IDbExecutor _db;
    public UserRepository(IDbExecutor db) => _db = db;

    private const string Columns = "user_id, full_name, email, password_hash, created_at, is_active";

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        await _db.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM users WHERE LOWER(email) = LOWER(@Email))", new { Email = email }, ct);

    public async Task<int> CreateAsync(string fullName, string email, string passwordHash, int stateId, int countryId,int districtId, string profileImagePath,CancellationToken ct) =>
        await _db.ExecuteScalarAsync<int>(
            @"INSERT INTO users (full_name, email, password_hash,state_id,country_id, district_id,profile_image_path)
              VALUES (@FullName, @Email, @PasswordHash, @StateId, @CountryId, @DistrictId,@Profile_image_path) RETURNING user_id",
            new { FullName = fullName, Email = email, PasswordHash = passwordHash, StateId= stateId, DistrictId = districtId, CountryId = countryId, Profile_image_path = profileImagePath }, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        _db.QueryFirstOrDefaultAsync<User>(
            $"SELECT {Columns} FROM users WHERE LOWER(email) = LOWER(@Email)", new { Email = email }, ct);

    public async Task<User?> GetByIdAsync(int userId, CancellationToken ct)
    {
        var user = await _db.QueryFirstOrDefaultAsync<User>(
            @"SELECT
              user_id,
              full_name,
              email,
              country_id,
              state_id,
              district_id
          FROM users
          WHERE user_id = @UserId",
            new { UserId = userId },
            ct
        );

        return user;
    }

    public async Task<List<User?>> GetAllUserAsync(CancellationToken ct)
    {
        var obj = await _db.QueryAsync<User>(
            $"select {Columns} From users",null,ct);
        return obj;
    }
    

    public async Task<List<State?>> GetStatesByCountryAsync(int countryId,CancellationToken ct)
    {
        var obj = await _db.QueryAsync<State>(
            $"select stateid,statename,countryid From states where CountryId=@CountryId Order By Statename", new { CountryId = countryId }, ct);
        return obj;
    }
    public async Task<List<State?>> GetAllStatesAsync(int countryId, CancellationToken ct)
    {
        var obj = await _db.QueryAsync<State>(
            $"select stateid,statename,countryid From states where CountryId=@CountryId Order By Statename", new { CountryId = countryId }, ct);
        return obj;
    }

    public async Task<List<District?>> GetDistrictByStateIdAsync(int stateId, CancellationToken ct)
    {
        var districts = await _db.QueryAsync<District>(
      @"SELECT districtid,districtname,stateid FROM districts WHERE StateId = @StateId ORDER BY DistrictName",new { StateId = stateId }, ct);
        return districts;
    }

    public async Task<List<Country?>> GetAllCountriesAsync(CancellationToken ct)
    {
        var obj = await _db.QueryAsync<Country>(
            $"select countryid,countryname,countrycode From countries", null, ct);
        return obj;
    }
}
