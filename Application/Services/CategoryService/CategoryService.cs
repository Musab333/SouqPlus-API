using Application.Repositories;
using Application.Services.CategoryService.DTOs;
using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.CategoryService
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRrepository<Category> _categoryRepo;
        private readonly IGenericRrepository<CategoryCommissionRate> _commissionRateRepo;

        public CategoryService(
            IGenericRrepository<Category> categoryRepo,
            IGenericRrepository<CategoryCommissionRate> commissionRateRepo)
        {
            _categoryRepo = categoryRepo;
            _commissionRateRepo = commissionRateRepo;
        }

        public async Task CreateCategory(CreateCategoryRequestTDO requestTDO)
        {
            // Validate unique name
            var nameExists = await _categoryRepo.GetAll().AnyAsync(x => x.Name.ToLower() == requestTDO.Name.ToLower());
            if (nameExists)
            {
                throw new Exception($"Category with name '{requestTDO.Name}' already exists.");
            }

            // Validate parent category if provided
            if (requestTDO.ParentId.HasValue)
            {
                var parentExists = await _categoryRepo.GetAll().AnyAsync(x => x.CategoryId == requestTDO.ParentId.Value);
                if (!parentExists)
                {
                    throw new Exception("Parent category does not exist.");
                }
            }

            // Create category entity. Set CategoryCommissionId to 0 temporarily because it's not nullable in the DB.
            var category = new Category
            {
                Name = requestTDO.Name,
                Image = requestTDO.Image,
                IsActive = requestTDO.IsActive,
                ParentId = requestTDO.ParentId,
                CategoryCommissionId = 0 
            };

            await _categoryRepo.InsertAsync(category);
            await _categoryRepo.SaveChangesAsync();

            // Create the corresponding CategoryCommissionRate
            var commissionRate = new CategoryCommissionRate
            {
                CategoryId = category.CategoryId,
                CategoryName = category.Name,
                CommissionRate = requestTDO.CommissionRate,
                CreatedAt = DateTime.UtcNow
            };

            await _commissionRateRepo.InsertAsync(commissionRate);
            await _commissionRateRepo.SaveChangesAsync();

            // Update the category with the created commission rate ID
            category.CategoryCommissionId = commissionRate.CategoryCommissionId;
            _categoryRepo.Update(category);
            await _categoryRepo.SaveChangesAsync();
        }

        public async Task UpdateCategory(int id, UpdateCategoryRequestTDO requestTDO)
        {
            var category = await _categoryRepo.GetAll()
                .Include(c => c.categoryCommissionRate)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                throw new Exception("Category not found.");
            }

            // Validate unique name
            var nameExists = await _categoryRepo.GetAll()
                .AnyAsync(x => x.Name.ToLower() == requestTDO.Name.ToLower() && x.CategoryId != id);
            if (nameExists)
            {
                throw new Exception($"Category with name '{requestTDO.Name}' already exists.");
            }

            // Validate parent
            if (requestTDO.ParentId.HasValue)
            {
                if (requestTDO.ParentId.Value == id)
                {
                    throw new Exception("A category cannot be its own parent.");
                }
                var parentExists = await _categoryRepo.GetAll().AnyAsync(x => x.CategoryId == requestTDO.ParentId.Value);
                if (!parentExists)
                {
                    throw new Exception("Parent category does not exist.");
                }
            }

            category.Name = requestTDO.Name;
            category.Image = requestTDO.Image;
            category.IsActive = requestTDO.IsActive;
            category.ParentId = requestTDO.ParentId;

            // Update commission rate if it exists, or create a new one
            if (category.categoryCommissionRate != null)
            {
                category.categoryCommissionRate.CategoryName = requestTDO.Name;
                category.categoryCommissionRate.CommissionRate = requestTDO.CommissionRate;
                _commissionRateRepo.Update(category.categoryCommissionRate);
            }
            else
            {
                var commissionRate = new CategoryCommissionRate
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.Name,
                    CommissionRate = requestTDO.CommissionRate,
                    CreatedAt = DateTime.UtcNow
                };
                await _commissionRateRepo.InsertAsync(commissionRate);
                await _commissionRateRepo.SaveChangesAsync();
                category.CategoryCommissionId = commissionRate.CategoryCommissionId;
            }

            _categoryRepo.Update(category);
            await _categoryRepo.SaveChangesAsync();
        }

        public async Task DeleteCategory(int id)
        {
            var category = await _categoryRepo.GetAll()
                .Include(c => c.categoryCommissionRate)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                throw new Exception("Category not found.");
            }

            // Check for dependent products
            var hasProducts = await _categoryRepo.GetAll().AnyAsync(c => c.CategoryId == id && c.Products.Any());
            if (hasProducts)
            {
                throw new Exception("Cannot delete category because it contains products.");
            }

            // Check for dependent subcategories
            var hasSubCategories = await _categoryRepo.GetAll().AnyAsync(c => c.ParentId == id);
            if (hasSubCategories)
            {
                throw new Exception("Cannot delete category because it contains subcategories.");
            }

            // Delete commission rate first to avoid constraint conflicts
            if (category.categoryCommissionRate != null)
            {
                _commissionRateRepo.Delete(category.categoryCommissionRate);
                await _commissionRateRepo.SaveChangesAsync();
            }

            _categoryRepo.Delete(category);
            await _categoryRepo.SaveChangesAsync();
        }

        public async Task<GetCategoryResponseTDO> GetCategoryById(int id)
        {
            var category = await _categoryRepo.GetAll()
                .Include(c => c.Parent)
                .Include(c => c.categoryCommissionRate)
                .Include(c => c.Products)
                .Include(c => c.Children)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                throw new Exception("Category not found.");
            }

            return MapToResponse(category);
        }

        public async Task<List<GetCategoryResponseTDO>> GetAllCategories()
        {
            var categories = await _categoryRepo.GetAll()
                .Include(c => c.Parent)
                .Include(c => c.categoryCommissionRate)
                .Include(c => c.Products)
                .Include(c => c.Children)
                .ToListAsync();

            // Return root-level categories with their hierarchy, or flat list?
            // Usually we return all, but we can map them properly. Let's return all categories.
            return categories.Select(MapToResponse).ToList();
        }

        public async Task<List<GetCategoryResponseTDO>> GetSubCategories(int parentId)
        {
            var subCategories = await _categoryRepo.GetAll()
                .Include(c => c.Parent)
                .Include(c => c.categoryCommissionRate)
                .Include(c => c.Products)
                .Include(c => c.Children)
                .Where(c => c.ParentId == parentId)
                .ToListAsync();

            return subCategories.Select(MapToResponse).ToList();
        }

        private GetCategoryResponseTDO MapToResponse(Category category)
        {
            return new GetCategoryResponseTDO
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Image = category.Image,
                IsActive = category.IsActive,
                ParentId = category.ParentId,
                ParentName = category.Parent?.Name,
                ProductsCount = category.Products?.Count ?? 0,
                CommissionRate = category.categoryCommissionRate?.CommissionRate ?? 0,
                Children = category.Children?.Select(c => new GetCategoryResponseTDO
                {
                    CategoryId = c.CategoryId,
                    Name = c.Name,
                    Image = c.Image,
                    IsActive = c.IsActive,
                    ParentId = c.ParentId,
                    ProductsCount = c.Products?.Count ?? 0
                }).ToList() ?? new List<GetCategoryResponseTDO>()
            };
        }
    }
}
