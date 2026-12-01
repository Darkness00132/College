using College.Api.Helpers;
using College.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace College.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult MapError(Error error) =>
        ApiProblemFactory.ToActionResult(error, HttpContext);
}