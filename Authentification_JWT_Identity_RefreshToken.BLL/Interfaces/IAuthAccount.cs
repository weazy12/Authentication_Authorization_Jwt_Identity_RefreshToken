using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests;
using FluentResults;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Interfaces
{
    public interface IAuthAccount
    {
        Task<Result> RegisterAsync(RegisterRequest registerRequest);


    }
}
