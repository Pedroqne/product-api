using product_servicee.Dtos;

namespace product_servicee.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
        Task<ProductDto> GetProductsById(int id);
        Task AddProduct(ProductDto categoryDto);
        Task UpdateProduct(ProductDto categoryDto);
        Task RemoveProduct(int id);
    }
}
