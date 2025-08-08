using Microsoft.AspNetCore.Mvc;
using product_servicee.Dtos;
using product_servicee.Services;
using System.Xml.Linq;

namespace product_servicee.Controllers
{
    [Route("/product")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var productsDto = await _productService.GetProducts();

            if (productsDto is null)
                return NotFound("Produtos não encontrados.");
            return Ok(productsDto);
        }

        [HttpGet("{id:int}", Name = "GetProducts")]
        public async Task<ActionResult<CategoryDto>> Get(int id)
        {
            var productDto = await _productService.GetProductsById(id);
            if (productDto == null)
            {
                return NotFound("Produtos não encontrados.");
            }
            return Ok(productDto);


        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ProductDto productDto)
        {
            if (productDto == null)
                return BadRequest("Dados incorretos");

            await _productService.AddProduct(productDto);

            return new CreatedAtRouteResult("GetProducts", new { id = productDto.Id },
            productDto);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] ProductDto productDto)
        {
            if (id != productDto.Id)
                return BadRequest();

            if (productDto is null)
                return BadRequest();

            await _productService.UpdateProduct(productDto);
            return Ok(productDto);
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ProductDto>> Delete(int id)
        {
            var productDto = await _productService.GetProductsById(id);
            if (productDto == null)
            {
                return NotFound("Categoria não encontrada.");
            }

            await _productService.RemoveProduct(id);

            return Ok(productDto);
        }

    }
}
