using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Responses;
using Authentification_JWT_Identity_RefreshToken.BLL.Interfaces;
using Authentification_JWT_Identity_RefreshToken.BLL.Services;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Login
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, Result<LoginResponse>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IAuthTokenProcessor _authTokenProcessor;
        public LoginUserHandler(UserManager<User> userManager, IAuthTokenProcessor authTokenProcessor)
        {
            
            _userManager = userManager;
            _authTokenProcessor = authTokenProcessor;
        }

        public async Task<Result<LoginResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.LoginRequest.Email);

            if (user == null)
            {
                return Result.Fail(new Error("User not found in database"));
            }
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.LoginRequest.Password);
            if (!isPasswordValid)
            {
                return Result.Fail(new Error("Invalid password"));
            }

            var (jwtToken, expirationDateInUtc) = _authTokenProcessor.GenerateJwtToken(user);
            var refreshTokenValue = _authTokenProcessor.GenerateRefreshToken();
            var refreshTokenExpirationDateInUtc = DateTime.UtcNow.AddDays(7);

            user.RefreshToken = refreshTokenValue;
            user.RefreshTokenExpiresAtUtc = refreshTokenExpirationDateInUtc;
            await _userManager.UpdateAsync(user);

            _authTokenProcessor.WriteAuthTokenAsHttpOnlyCookie("ACCESS_TOKEN", jwtToken, refreshTokenExpirationDateInUtc);
            _authTokenProcessor.WriteAuthTokenAsHttpOnlyCookie("REFRESH_TOKEN", user.RefreshToken, refreshTokenExpirationDateInUtc);

            return Result.Ok(new LoginResponse
            {
                ResponceMessage = "User successfully logged in"
            });
        }
    }
}
