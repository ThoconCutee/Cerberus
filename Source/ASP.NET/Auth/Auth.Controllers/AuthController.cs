using Auth.BusinessContract.DTOs;
using Auth.BusinessContract.Services;
using Common.DTO;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class AuthController(
    IAuthService authService) : ControllerBase
  {
    #region Auth APIs
    [HttpPost("SignIn")]
    public async Task<IServiceResult> SignIn([FromBody] SignInRequest signInRequest)
    {
      var result = await authService.SignInLegacyAsync(signInRequest);
      return result;
    }
    #endregion

    #region Legacy Auth APIs
    // Sign up API
    [HttpPost("signup/legacy")]
    public async Task<IServiceResult> SignUpLegacy([FromBody] SignUpRequest signUpRequest)
    {
      var result = await authService.SignUpLegacyAsync(signUpRequest);
      return result;
    }

    // Login API
    [HttpPost("signin/legacy")]
    public async Task<IServiceResult> SignInLegacy([FromBody] SignInRequest signInRequest)
    {
      var result = await authService.SignInLegacyAsync(signInRequest);
      return result;
    }
    #endregion
  }
}
