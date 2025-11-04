using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Entities
{
    public class User : IdentityUser<int>
    {
        public string? FirstName { get; set; } 

        public string? LastName { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime RefreshTokenExpiresAtUtc { get; set; }
    }
}
