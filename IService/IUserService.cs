using FinTrack.API.Common;
using FinTrack.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.IService
{
    public interface IUserService
    {
        public  Task<List<User>> GetAllUsersAsync(CancellationToken ct);
        public Task<User> GetUserByIdAsync(int userId, CancellationToken ct);
        public  Task<List<District>> GetDisctrictByStateIdAsync(int stateId, CancellationToken ct);
        public  Task<List<State>> GetAllStatesAsync(int countryid, CancellationToken ct);
        public  Task<List<Country>> GetAllCountriesAsync(CancellationToken ct);

    }
}
