using AutoMapper;
using product_servicee.Dtos;
using product_servicee.Models;
using product_servicee.Repositories;
using System.Collections.Generic;

namespace product_servicee.Services
{
    public class ProductService : IProductService
    {

        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetProducts()
        {
            var products = await _repository.GetAll();
            var productsDto = _mapper.Map<IEnumerable<ProductDto>>(products);
            return productsDto;
        }

        public async Task<ProductDto> GetProductsById(int id)
        {
            var product = await _repository.GetById(id);
            var productDto = _mapper.Map<ProductDto>(product);
            return productDto;
        }

        public async Task AddProduct(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _repository.Create(product);
            productDto.Id = product.Id;
        }


        public async Task RemoveProduct(int id)
        {
            var product = _repository.GetById(id).Result;
            await _repository.Delete(product.Id);
        }

        public async Task UpdateProduct(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);
            await _repository.Update(product);
        }
    }
}
