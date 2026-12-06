using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.IService;
using FinTrack.API.Models;
using FinTrack.API.Repositories;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinTrack.API.Controllers;

[Route("api/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _auth;
    private readonly IUserRepository _user;
    private readonly IUserService _userService;
    public AuthController(IAuthService auth, IUserRepository user, IUserService userService)
    {
        _auth = auth;
        _user = user;
        _userService = userService;
    }

    [AllowAnonymous, HttpPost("register")]
    [Consumes("multipart/form-data")]

    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register([FromForm] RegisterRequest request, CancellationToken ct)
    {
        var obj = await _auth.RegisterAsync(request, ct);
        return Success(obj);
    }

    [AllowAnonymous, HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request, CancellationToken ct)
    {
       var loginReq= await _auth.LoginAsync(request, ct);
        return Success(loginReq);
    }
    //[HttpGet("all-user")]
    //public async Task<ActionResult<ApiResponse<List<User>>>> GetAllUser(CancellationToken ct)
    //{
    //    var userList = await _auth.GetAllUsersAsync(ct);
    //    return Success(userList);
    //}

    [AllowAnonymous, HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh(RefreshTokenRequest request, CancellationToken ct) =>
        Success(await _auth.RefreshAsync(request.RefreshToken, ct));

    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout(RefreshTokenRequest request, CancellationToken ct)
    {
        await _auth.LogoutAsync(UserId, request.RefreshToken, ct);
        return Success("Logged out.");
    }
    [AllowAnonymous,HttpGet("get-all-Countries")]
    public async Task<ActionResult<ApiResponse<List<Country>>>> GetAllCountriesAsync(CancellationToken ct)
    {
        try
        {
            var countries = await _userService.GetAllCountriesAsync(ct);
            return Success(countries);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
    [AllowAnonymous,HttpGet("{countryid:int}/get-states-by-country")]
    public async Task<ActionResult<ApiResponse<List<State>>>> GetAllStatesAsync(int countryid,CancellationToken ct)
    {
        try
        {
            var states = await _userService.GetAllStatesAsync(countryid,ct);            
            return Success(states);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [AllowAnonymous,HttpGet("{stateid:int}/get-districts-by-state")]
    public async Task<ActionResult<ApiResponse<List<District>>>> GetDisctrictByStateIdAsync(int stateId, CancellationToken ct)
    {
        try
        {
            //public Task<List<District>> GetDisctrictByStateIdAsync(int stateId, CancellationToken ct);
            var districts = await _userService.GetDisctrictByStateIdAsync(stateId,ct);
            return Success(districts);
        }
        catch (Exception ex)
        {
            return (StatusCode(500, $"Internal server error: {ex.Message}"));
        }
    }
    [Authorize]
    [HttpGet("get-user-by-id")]
    public async Task<ActionResult<ApiResponse<User>>> GetUserByIdAsync( CancellationToken ct)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(UserId, ct);
            if (user == null)
            {
                return NotFound($"User with ID {UserId} not found.");
            }
            return Success(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
    //[HttpPost("update-profile")]

    //public async Task<ActionResult<ApiResponse<RegisterRequest>>> UpdateProdileAsync(CancellationToken ct)
    //{
    //    try
    //    {
    //        var users = await _userService.UpdateProdileAsync(ct);
    //        return Success(users);
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, $"Internal server error: {ex.Message}");
    //    }
    //}
}
