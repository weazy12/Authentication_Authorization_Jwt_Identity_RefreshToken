using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests;
using Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Login;
using Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.RefreshToken;
using Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Register;
using Microsoft.AspNetCore.Mvc;

namespace Authentification_JWT_Identity_RefreshToken.WebApi.Controllers.Auth
{
    public class AuthController : BaseController
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
        {
            var result = await Mediator.Send(new RegisterUserCommand(registerRequest));

            return HandleResult(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var result = await Mediator.Send(new LoginUserCommand(loginRequest));
            return HandleResult(result);
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var result = await Mediator.Send(new RefreshTokenCommand(HttpContext));
            return HandleResult(result);
        }
    }
}
