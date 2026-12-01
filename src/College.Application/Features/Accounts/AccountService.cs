using College.Application.Common.Results;
using College.Application.Features.Accounts.Dtos;
using College.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace College.Application.Features.Accounts
{
    public class AccountService(UserManager<AppUser> userManager,ITokenService tokenService)
    {
        public async Task<Result<AuthTokenPair>> LoginAsync(LoginRequest request)
        {
            var user = await userManager.FindByNameAsync(request.NationalId);
            if (user is null)
                return Result<AuthTokenPair>.Failure(new Error("USER_NOT_FOUND","user does not exist",ErrorType.NotFound));

            var tokens = await tokenService.GenerateTokenPairAsync(user);
            return Result<AuthTokenPair>.Success(tokens);
        }
    }
}
