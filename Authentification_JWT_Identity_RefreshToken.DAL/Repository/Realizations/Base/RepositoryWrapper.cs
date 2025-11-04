using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Authentification_JWT_Identity_RefreshToken.DAL.Data;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Auth;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Base;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Product;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Auth;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Product;

namespace Authentification_JWT_Identity_RefreshToken.DAL.Repository.Realizations.Base
{
    public class RepositoryWrapper : IRepositoryWrapper
    {
        private readonly AuthDbContext _dbContext;

        private IAuthRepository? _authRepository;

        private IProductRepository? _productRepository;

        public RepositoryWrapper(AuthDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IAuthRepository AuthRepository
        {
            get
            {
                if (_authRepository is null)
                {
                    _authRepository = new AuthRepository(_dbContext);
                }

                return _authRepository;
            }
        }

        public IProductRepository ProductRepository
        {
            get
            {
                if(_productRepository is null)
                {
                    
                    _productRepository = new ProductRepository(_dbContext);
                }

                return _productRepository;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
