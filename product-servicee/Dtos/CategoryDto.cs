using product_servicee.Models;
using System.Text.Json.Serialization;

namespace product_servicee.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string? CategoryName { get; set; }
        public string? Description { get; set; }

        [JsonIgnore]
        public ICollection<Product>? Products { get; set; }
    }
}
