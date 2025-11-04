using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Responses;
using FluentResults;
using MediatR;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Register
{
    public record RegisterUserCommand(RegisterRequest RegisterRequest): IRequest<Result<RegisterResponce>>;
}
