using Application.Services.CategoryService.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.CategoryService
{
    public interface ICategoryService
    {
        Task CreateCategory(CreateCategoryRequestTDO requestTDO);
        Task UpdateCategory(int id, UpdateCategoryRequestTDO requestTDO);
        Task DeleteCategory(int id);
        Task<GetCategoryResponseTDO> GetCategoryById(int id);
        Task<List<GetCategoryResponseTDO>> GetAllCategories();
        Task<List<GetCategoryResponseTDO>> GetSubCategories(int parentId);
    }
}
