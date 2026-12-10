using Auth.BusinessContract.DTOs;
using Common.DTO;

namespace Auth.BusinessContract.Services
{
  public interface IAuthService
  {
    public Task<ServiceResult<TokensResponse>> SignUpLegacyAsync(SignUpRequest signUpRequest);
    public Task<ServiceResult<TokensResponse>> SignInLegacyAsync(SignInRequest logInRequest);
  }
}
