namespace Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Auth.Requests
{
    public class RegisterRequest
    {
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public required string Password { get; init; }
    }
}
