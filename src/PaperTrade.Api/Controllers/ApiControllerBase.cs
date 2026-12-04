using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using PaperTrade.Core.Common;

namespace PaperTrade.Api.Controllers;


[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("User id is missing from the token.");

    protected ActionResult FromError<T>(Result<T> result) => result.Error switch
    {
        ErrorType.NotFound => Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound, title: "Not found"),
        ErrorType.Conflict => Problem(detail: result.Message, statusCode: StatusCodes.Status409Conflict, title: "Conflict"),
        _                  => Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest, title: "Invalid request")
    };
}