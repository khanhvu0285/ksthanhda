using System.Security.Claims;
using Hotel.Common;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers;

public abstract class BaseMvcController : Controller
{
    protected string CurrentUserName =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.Identity?.Name
        ?? string.Empty;

    protected IActionResult MapFailureResult(Result result) => MapFailureCode(result.Code);

    protected IActionResult MapFailureResult<T>(Result<T> result) => MapFailureCode(result.Code);

    protected static Result GetResponse(Result result)
    {
        if (!result.Success && result.Code != 200)
        {
            return Result.Fail(400, result.Message ?? "Thao tác thất bại.", result.Errors);
        }

        return Result.Ok(!string.IsNullOrEmpty(result.Message) ? result.Message : "Thành công");
    }

    protected static Result GetResponseService(Result result)
    {
        if (result.Code != 200 || !result.Success)
        {
            return Result.Fail(result.Code is 400 or 403 or 404 or 409 or 422 ? result.Code : 400, result.Message ?? "Thao tác thất bại.", result.Errors);
        }

        return Result.Ok(!string.IsNullOrEmpty(result.Message) ? result.Message : "Thành công");
    }

    private IActionResult MapFailureCode(int code) => code switch
    {
        401 => Unauthorized(),
        403 => Forbid(),
        404 => NotFound(),
        _ => RedirectToAction("Index", "Home")
    };
}
