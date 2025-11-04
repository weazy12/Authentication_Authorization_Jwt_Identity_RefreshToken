using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Base;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Auth
{
    public interface IAuthRepository : IRepositoryBase<User>    
    {
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}
