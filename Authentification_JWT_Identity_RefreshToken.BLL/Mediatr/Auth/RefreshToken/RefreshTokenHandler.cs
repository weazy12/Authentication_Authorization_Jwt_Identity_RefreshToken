using Authentification_JWT_Identity_RefreshToken.BLL.Interfaces;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Auth;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Base;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.RefreshToken
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<string>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IRepositoryWrapper _repositoryWrapper;
        private readonly IAuthTokenProcessor _authTokenProcessor;
        public RefreshTokenHandler(UserManager<User> userManager, IRepositoryWrapper repositoryWrapper, IAuthTokenProcessor authTokenProcessor)
        {
            _userManager = userManager;
            _repositoryWrapper = repositoryWrapper;
            _authTokenProcessor = authTokenProcessor;
        }
        public async Task<Result<string>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var refreshToken = request.httpContext.Request.Cookies["REFRESH_TOKEN"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                return Result.Fail("Refresh token is missing");
            }

            var user = await _repositoryWrapper.AuthRepository.GetUserByRefreshTokenAsync(refreshToken);

            if (user == null)
            {
                return Result.Fail("Invalid refresh token");
            }

            if (user.RefreshTokenExpiresAtUtc < DateTime.UtcNow)
            {
                return Result.Fail("Refresh token has expired");
            }
            var (jwtToken, expirationDateInUtc) = _authTokenProcessor.GenerateJwtToken(user);

            var refreshTokenValue = _authTokenProcessor.GenerateRefreshToken();
            var refreshTokenExpirationDateInUtc = DateTime.UtcNow.AddDays(7);

            user.RefreshToken = refreshTokenValue;
            user.RefreshTokenExpiresAtUtc = refreshTokenExpirationDateInUtc;

            await _userManager.UpdateAsync(user);

            _authTokenProcessor.WriteAuthTokenAsHttpOnlyCookie("ACCESS_TOKEN", jwtToken, expirationDateInUtc);
            _authTokenProcessor.WriteAuthTokenAsHttpOnlyCookie("REFRESH_TOKEN", user.RefreshToken, refreshTokenExpirationDateInUtc);

            return Result.Ok("Refresh was successful");
        }
    }
}
