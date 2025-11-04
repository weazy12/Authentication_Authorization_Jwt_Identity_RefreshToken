using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Responses;
using FluentResults;
using MediatR;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.Login
{
    public record LoginUserCommand(LoginRequest LoginRequest) : IRequest<Result<LoginResponse>>;
}
