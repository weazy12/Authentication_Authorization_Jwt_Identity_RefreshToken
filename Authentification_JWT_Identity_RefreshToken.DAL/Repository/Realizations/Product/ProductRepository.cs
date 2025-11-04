using Authentification_JWT_Identity_RefreshToken.DAL.Data;
using Authentification_JWT_Identity_RefreshToken.DAL.Entities;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Product;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Base;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Product
{
    public class ProductRepository : RepositoryBase<DAL.Entities.Product>, IProductRepository
    {
        public ProductRepository(AuthDbContext context) : base(context)
        {
        }
    }
}
