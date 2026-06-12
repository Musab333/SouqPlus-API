using Application.Services.CategoryService;
using Application.Services.CategoryService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequestTDO requestTDO)
        {
            await _categoryService.CreateCategory(requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Update/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequestTDO requestTDO)
        {
            await _categoryService.UpdateCategory(id, requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteCategory(id);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _categoryService.GetAllCategories();
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _categoryService.GetCategoryById(id);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("GetSubCategories/{parentId}")]
        public async Task<IActionResult> GetSubCategories(int parentId)
        {
            var result = await _categoryService.GetSubCategories(parentId);
            return Ok(result);
        }
    }
}
