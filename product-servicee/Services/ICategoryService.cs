using product_servicee.Dtos;
using product_servicee.Models;

namespace product_servicee.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetCategories();
        Task<CategoryDto> GetCategoryById(int id);
        Task AddCategory(CategoryDto categoryDto);
        Task UpdateCategory(CategoryDto categoryDto);
        Task RemoveCategory(int id);
    }
}
