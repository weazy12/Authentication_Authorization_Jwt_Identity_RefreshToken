using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Auth;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Product;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Base
{
    public interface IRepositoryWrapper
    {
        public IAuthRepository AuthRepository { get; }
        public IProductRepository ProductRepository { get; }
        public Task<int> SaveChangesAsync();

    }
}
