using AutoMapper;
using product_servicee.Models;

namespace product_servicee.Dtos.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();

            CreateMap<ProductDto, Product>().ReverseMap();

        }
    }
}
