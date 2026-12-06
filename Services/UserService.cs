using FinTrack.API.Common;
using FinTrack.API.IService;
using FinTrack.API.Models;
using FinTrack.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;

        public UserService(IUserRepository users) 
        {
            _users = users;
        }
        public async Task<List<User>> GetAllUsersAsync(CancellationToken ct)
        {
            var users = await _users.GetAllUserAsync(ct);
            return users;
        }
        public async Task<List<Country>> GetAllCountriesAsync(CancellationToken ct)
        {
            var countries = await _users.GetAllCountriesAsync(ct);
            return countries;

        }

        public Task<List<State>> GetAllStatesAsync(int countryid, CancellationToken ct)
        {
            var states = _users.GetAllStatesAsync(countryid, ct);
            return states;
        }

        public Task<List<District>> GetDisctrictByStateIdAsync(int stateId, CancellationToken ct)
        {
            var districts = _users.GetDistrictByStateIdAsync(stateId, ct);
            return districts;
        }

        public Task<User> GetUserByIdAsync(int UserId, CancellationToken ct)
        {
            var user = _users.GetByIdAsync(UserId, ct);
            return user;
        }
    }
}
