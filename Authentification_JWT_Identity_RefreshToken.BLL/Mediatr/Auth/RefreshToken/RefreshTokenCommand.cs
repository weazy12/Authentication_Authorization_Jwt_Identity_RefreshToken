using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Auth.RefreshToken
{
    public record RefreshTokenCommand(HttpContext httpContext) : IRequest<Result<string>>;
}
