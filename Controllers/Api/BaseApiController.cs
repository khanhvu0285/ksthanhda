using System.Security.Claims;
using Hotel.Common;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers.Api;

[ApiController]
[Produces("application/json")]
[AutoValidateAntiforgeryToken]
public abstract class BaseApiController : ControllerBase
{
    protected string CurrentUserName =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.Identity?.Name
        ?? string.Empty;

    protected ActionResult<Result> FromResult(Result result)
    {
        var statusCode = NormalizeStatusCode(result.Code, result.Success);
        return StatusCode(statusCode, result);
    }

    protected ActionResult<Result<T>> FromResult<T>(Result<T> result)
    {
        var statusCode = NormalizeStatusCode(result.Code, result.Success);
        return StatusCode(statusCode, result);
    }

    private static int NormalizeStatusCode(int code, bool success)
    {
        if (success)
        {
            return code is >= 200 and < 300 ? code : StatusCodes.Status200OK;
        }

        return code is >= 400 and < 600 ? code : StatusCodes.Status400BadRequest;
    }
}
