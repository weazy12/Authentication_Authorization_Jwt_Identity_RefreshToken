using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.DAL.Data;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Auth;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Base;
using Microsoft.EntityFrameworkCore;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Auth
{
    public class AuthRepository : RepositoryBase<User>, IAuthRepository
    {
        private readonly AuthDbContext _dbContext;
        public AuthRepository(AuthDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);

            return user;
        }
    }
}
