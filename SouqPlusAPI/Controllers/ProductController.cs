using Application.Services.ProductService;
using Application.Services.ProductService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequestTDO requestTDO)
        {
            await _productService.CreateProduct(requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("Update/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequestTDO requestTDO)
        {
            await _productService.UpdateProduct(id, requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Vendor,Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteProduct(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _productService.GetProductById(id);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAllProducts([FromBody] GetProductsRequestTDO requestTDO)
        {
            var result = await _productService.GetAllProducts(requestTDO);
            return Ok(result);
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("GetMyProducts")]
        public async Task<IActionResult> GetMyProducts([FromBody] GetProductsRequestTDO requestTDO)
        {
            var result = await _productService.GetMyProducts(requestTDO);
            return Ok(result);
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("AddImage/{productId}")]
        public async Task<IActionResult> AddProductImage(int productId, [FromBody] AddProductImageRequestTDO requestTDO)
        {
            await _productService.AddProductImage(productId, requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Vendor")]
        [HttpDelete("DeleteImage/{imageId}")]
        public async Task<IActionResult> DeleteProductImage(int imageId)
        {
            await _productService.DeleteProductImage(imageId);
            return Ok();
        }
    }
}
