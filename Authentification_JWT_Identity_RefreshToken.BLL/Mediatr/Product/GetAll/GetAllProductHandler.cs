using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Authentification_JWT_Identity_RefreshToken.BLL.DTOs.Product;
using Authentification_JWT_Identity_RefreshToken.DAL.Repository.Interfaces.Base;
using AutoMapper;
using FluentResults;
using MediatR;

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.GetAll
{
    public class GetAllProductHandler : IRequestHandler<GetAllProductsQuery, Result<IEnumerable<ProductDto>>>
    {
        private readonly IRepositoryWrapper _repositoryWrapper;
        private readonly IMapper _mapper;
        public GetAllProductHandler(IRepositoryWrapper repositoryWrapper, IMapper mapper)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
        }
        public async Task<Result<IEnumerable<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repositoryWrapper.ProductRepository.GetAllAsync();

            if(products == null)
            {
                string errorMessage = "No products found";
                return Result.Fail<IEnumerable<ProductDto>>(errorMessage);
            }

            var dtos = _mapper.Map<IEnumerable<ProductDto>>(products);
            return Result.Ok(dtos);
        }
    }
}
