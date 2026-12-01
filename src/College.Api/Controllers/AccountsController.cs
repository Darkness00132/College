using Asp.Versioning;
using College.Application.Features.Accounts;
using College.Application.Features.Accounts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace College.Api.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/accounts")]
    [ApiVersion("1.0")]
    public class AccountsController(AccountService service) : ApiControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await service.LoginAsync(request);
            if(result.IsFailure) return MapError(result.Error);
            return Ok(result.Value);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount()
        {
            return Ok();
        }

        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPassword()
        {
            return Ok();
        }
    }
}
