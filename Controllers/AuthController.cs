using FinTrack.API.Common;
using FinTrack.API.DTOs;
using FinTrack.API.Models;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[Route("api/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [AllowAnonymous, HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(RegisterRequest request, CancellationToken ct) =>
        CreatedSuccess("/api/auth/login", await _auth.RegisterAsync(request, ct), "Registration successful.");

    [AllowAnonymous, HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginRequest request, CancellationToken ct)
    {
       var loginReq= await _auth.LoginAsync(request, ct);
        return Success(loginReq);
    }
    [HttpGet("all-user")]
    public async Task<ActionResult<ApiResponse<List<User>>>> GetAllUser(CancellationToken ct)
    {
        var userList = await _auth.GetAllUsersAsync(ct);
        return Success(userList);
    }

    [AllowAnonymous, HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh(RefreshTokenRequest request, CancellationToken ct) =>
        Success(await _auth.RefreshAsync(request.RefreshToken, ct));

    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout(RefreshTokenRequest request, CancellationToken ct)
    {
        await _auth.LogoutAsync(UserId, request.RefreshToken, ct);
        return Success("Logged out.");
    }
}
