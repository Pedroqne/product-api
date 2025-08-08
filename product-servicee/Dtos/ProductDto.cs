using product_servicee.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace product_servicee.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string? Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(200)]
        public string? Description { get; set; }


        [JsonIgnore]
        public Category? Category { get; set; }
        public int CategoryId { get; set; }
    }
}
