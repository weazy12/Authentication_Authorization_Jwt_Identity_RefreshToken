namespace Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests
{
    public class LoginRequest
    {
        public required string Email { get; init; }
        public required string Password { get; init; }
    }
}
