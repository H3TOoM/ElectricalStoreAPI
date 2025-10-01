using ElectricalStoreAPI.DTOs;
using ElectricalStoreAPI.Services.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ElectricalStoreAPI.Controllers
{
    [Route( "api/[controller]" )]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController( IProductService productService )
        {
            _productService = productService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok( products );
        }


        [HttpGet( "{id}" )]
        public async Task<IActionResult> GetProductById( int id )
        {
            var product = await _productService.GetProductByIdAsync( id );
            if (product == null)
            {
                return NotFound( $"Product with id {id} not found." );
            }
            return Ok( product );
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct( [FromBody] ProductCreateDto productCreateDto )
        {
            if (!ModelState.IsValid)
            {
                return BadRequest( ModelState );
            }
            var createdProduct = await _productService.AddProductAsync( productCreateDto );
            return CreatedAtAction( nameof( GetProductById ), new { id = createdProduct.Id }, createdProduct );
        }

        [HttpPut( "{id}" )]
        public async Task<IActionResult> UpdateProduct( int id, [FromBody] ProductUpdateDto productUpdateDto )
        {
            if (!ModelState.IsValid)
            {
                return BadRequest( ModelState );
            }
            try
            {
                var updatedProduct = await _productService.UpdateProductAsync( id, productUpdateDto );
                return Ok( updatedProduct );
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound( ex.Message );
            }
        }


        [HttpDelete( "{id}" )]
        public async Task<IActionResult> DeleteProduct( int id )
        {
            try
            {
                var result = await _productService.DeleteProductAsync( id );
                if (result)
                {
                    return NoContent();
                }
                return NotFound( $"Product with id {id} not found." );
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound( ex.Message );
            }
        }



    }
}
