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

namespace Authentification_JWT_Identity_RefreshToken.BLL.Mediatr.Product.Create
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
    {
        private readonly IMapper _mapper;
        private readonly IRepositoryWrapper _repositoryWrapper;
        public CreateProductHandler(IMapper mapper, IRepositoryWrapper repositoryWrapper)
        {
            
            _mapper = mapper;
            _repositoryWrapper = repositoryWrapper;
        }
        public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var productEntity = _mapper.Map<DAL.Entities.Product>(request.CreateProductDto);
            await _repositoryWrapper.ProductRepository.CreateAsync(productEntity);

            if(await _repositoryWrapper.SaveChangesAsync() > 0)
            {
                var productDto = _mapper.Map<ProductDto>(productEntity);
                return Result.Ok(productDto);
            }
            
            return Result.Fail<ProductDto>("Failed to create product");
        }
    }
}
