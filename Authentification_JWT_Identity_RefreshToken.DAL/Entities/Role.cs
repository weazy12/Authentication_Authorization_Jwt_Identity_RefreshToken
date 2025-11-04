using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Entities
{
    public class Role : IdentityRole<int>
    {
        public string? Description { get; set; }
    }
}
