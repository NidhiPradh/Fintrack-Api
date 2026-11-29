using FinTrack.API.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>Always derived from the JWT. Never accepted from the client.</summary>
    protected int UserId => User.GetUserId();

    protected ActionResult<ApiResponse<T>> Success<T>(T data, string? message = null) =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<T>> CreatedSuccess<T>(string location, T data, string? message = null) =>
        Created(location, ApiResponse<T>.Ok(data, message));

    protected ActionResult<ApiResponse<object>> Success(string message) =>
        Ok(ApiResponse<object>.Ok(new { }, message));
}
