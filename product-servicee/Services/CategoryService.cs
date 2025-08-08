
using AutoMapper;
using product_servicee.Dtos;
using product_servicee.Models;
using product_servicee.Repositories;

namespace product_servicee.Services
{
    public class CategoryService : ICategoryService
    {

        private readonly IMapper _mapper;
        private readonly ICategoryRepository _repository;

        public CategoryService(IMapper mapper, ICategoryRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }



        public async Task<IEnumerable<CategoryDto>> GetCategories()
        {
            var categories = await _repository.GetAll();
            var categoriesDto = _mapper.Map<IEnumerable<CategoryDto>>(categories);
            return categoriesDto;
        }


        public async Task<CategoryDto> GetCategoryById(int id)
        {
            var categoryEntity = await _repository.GetById(id);
            return _mapper.Map<CategoryDto>(categoryEntity);
        }

        public async Task AddCategory(CategoryDto categoryDto)
        {
            var categoryEntity = _mapper.Map<Category>(categoryDto);
            await _repository.Create(categoryEntity);
            categoryDto.Id = categoryEntity.Id;
        }

        public async Task RemoveCategory(int id)
        {
            var categoryEntity = _repository.GetById(id).Result;
            await _repository.Delete(categoryEntity.Id);
        }

        public async Task UpdateCategory(CategoryDto categoryDto)
        {
            var categoryEntity = _mapper.Map<Category>(categoryDto);
            await _repository.Update(categoryEntity);
        }
    }
}
