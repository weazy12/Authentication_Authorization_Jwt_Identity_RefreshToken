using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Responses;
using Authentification_JWT_Identity_RefreshToken.BLL.Interfaces;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces;
using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Register
{

    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, Result<RegisterResponce>>
    {
        private readonly IAuthTokenProcessor _tokenProcessor;
        private readonly UserManager<User> _userManager;
        public RegisterUserHandler(IAuthTokenProcessor authTokenProcessor, UserManager<User> userManager)
        {
            _tokenProcessor = authTokenProcessor;
            _userManager = userManager;
        }
        public async Task<Result<RegisterResponce>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.RegisterRequest.Email);
            if (user != null)
            {
                return Result.Fail("User was created");
            }

            var newUser = new User();
            newUser.FirstName = request.RegisterRequest.FirstName;
            newUser.LastName = request.RegisterRequest.LastName;
            newUser.Email = request.RegisterRequest.Email;
            newUser.PasswordHash = _userManager.PasswordHasher.HashPassword(newUser, request.RegisterRequest.Password);
            newUser.UserName = request.RegisterRequest.Email;

            var result = await _userManager.CreateAsync(newUser);

            if (!result.Succeeded)
            {
                return Result.Fail("Failed to create");
            }
            await _userManager.AddToRoleAsync(newUser, "User");
            var response = new RegisterResponce
            {
                ResponceMessage = "User successfully registered"
            };

            return Result.Ok(response);
        }
    }
}
