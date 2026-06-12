using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.FileService;
using Application.Services.ProductService.DTOs;
using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.ProductService
{
    public class ProductService : IProductService
    {
        private readonly IGenericRrepository<Product> _productRepo;
        private readonly IGenericRrepository<ProductImage> _productImageRepo;
        private readonly IGenericRrepository<Vendor> _vendorRepo;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileService _fileService;

        public ProductService(
            IGenericRrepository<Product> productRepo,
            IGenericRrepository<ProductImage> productImageRepo,
            IGenericRrepository<Vendor> vendorRepo,
            ICurrentUserService currentUserService,
            IFileService fileService)
        {
            _productRepo = productRepo;
            _productImageRepo = productImageRepo;
            _vendorRepo = vendorRepo;
            _currentUserService = currentUserService;
            _fileService = fileService;
        }

        public async Task CreateProduct(CreateProductRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId);
            if (vendor == null)
            {
                throw new Exception("Logged in user is not registered as a vendor.");
            }

            var product = new Product
            {
                NameProduct = requestTDO.NameProduct,
                Description = requestTDO.Description,
                Price = requestTDO.Price,
                SalePrice = requestTDO.SalePrice,
                StockQuantity = requestTDO.StockQuantity,
                CategoryId = requestTDO.CategoryId,
                ImageUrl = requestTDO.ImageUrl,
                IsActive = requestTDO.IsActive,
                VendorId = vendor.VendorId,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepo.InsertAsync(product);
            await _productRepo.SaveChangesAsync();
        }

        public async Task UpdateProduct(int id, UpdateProductRequestTDO requestTDO)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            await ValidateOwnership(product.VendorId);

            product.NameProduct = requestTDO.NameProduct;
            product.Description = requestTDO.Description;
            product.Price = requestTDO.Price;
            product.SalePrice = requestTDO.SalePrice;
            product.StockQuantity = requestTDO.StockQuantity;
            product.CategoryId = requestTDO.CategoryId;
            product.ImageUrl = requestTDO.ImageUrl;
            product.IsActive = requestTDO.IsActive;

            _productRepo.Update(product);
            await _productRepo.SaveChangesAsync();
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _productRepo.GetAll()
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            await ValidateOwnership(product.VendorId);

            // Delete main product image
            _fileService.DeleteFile(product.ImageUrl);

            // Delete gallery images
            if (product.Images != null)
            {
                foreach (var img in product.Images)
                {
                    _fileService.DeleteFile(img.ImageUrl);
                    _productImageRepo.Delete(img);
                }
            }

            _productRepo.Delete(product);
            await _productRepo.SaveChangesAsync();
        }

        public async Task<GetProductResponseTDO> GetProductById(int id)
        {
            var product = await _productRepo.GetAll()
                .Include(p => p.Vendor)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            return MapToResponse(product);
        }

        public async Task<PaginationResponseDTO<GetProductResponseTDO>> GetAllProducts(GetProductsRequestTDO requestTDO)
        {
            var query = _productRepo.GetAll()
                .Include(p => p.Vendor)
                .Include(p => p.Category)
                .Include(p => p.Images)
                .AsQueryable();

            query = ApplyFilters(query, requestTDO);

            var count = await query.CountAsync();

            var products = await query
                .OrderByDescending(p => p.ProductId)
                .Skip(requestTDO.PageIndex * requestTDO.PageSize)
                .Take(requestTDO.PageSize)
                .ToListAsync();

            var result = products.Select(MapToResponse).ToList();

            return new PaginationResponseDTO<GetProductResponseTDO>
            {
                Items = result,
                Count = count
            };
        }

        public async Task<PaginationResponseDTO<GetProductResponseTDO>> GetMyProducts(GetProductsRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId);
            if (vendor == null)
            {
                throw new Exception("Logged in user is not registered as a vendor.");
            }

            requestTDO.VendorId = vendor.VendorId;

            return await GetAllProducts(requestTDO);
        }

        public async Task AddProductImage(int productId, AddProductImageRequestTDO requestTDO)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            await ValidateOwnership(product.VendorId);

            var productImage = new ProductImage
            {
                ProductId = productId,
                ImageUrl = requestTDO.ImageUrl,
                IsPrimary = requestTDO.IsPrimary
            };

            await _productImageRepo.InsertAsync(productImage);
            await _productImageRepo.SaveChangesAsync();
        }

        public async Task DeleteProductImage(int imageId)
        {
            var image = await _productImageRepo.GetAll()
                .Include(img => img.Product)
                .FirstOrDefaultAsync(img => img.ProductImageId == imageId);

            if (image == null)
            {
                throw new Exception("Product image not found.");
            }

            await ValidateOwnership(image.Product.VendorId);

            // Delete file from disk
            _fileService.DeleteFile(image.ImageUrl);

            _productImageRepo.Delete(image);
            await _productImageRepo.SaveChangesAsync();
        }

        private async Task ValidateOwnership(int productVendorId)
        {
            var userRole = _currentUserService.Role;
            if (userRole == "Admin") return;

            var userId = _currentUserService.UserId;
            var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId);
            if (vendor == null || vendor.VendorId != productVendorId)
            {
                throw new Exception("You do not have permission to manage this product.");
            }
        }

        private IQueryable<Product> ApplyFilters(IQueryable<Product> query, GetProductsRequestTDO filters)
        {
            if (filters.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filters.CategoryId.Value);
            }

            if (filters.VendorId.HasValue)
            {
                query = query.Where(p => p.VendorId == filters.VendorId.Value);
            }

            if (filters.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filters.MinPrice.Value);
            }

            if (filters.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filters.MaxPrice.Value);
            }

            if (!string.IsNullOrEmpty(filters.SearchTerm))
            {
                var term = filters.SearchTerm.ToLower();
                query = query.Where(p => p.NameProduct.ToLower().Contains(term) || (p.Description != null && p.Description.ToLower().Contains(term)));
            }

            return query;
        }

        private static GetProductResponseTDO MapToResponse(Product product)
        {
            return new GetProductResponseTDO
            {
                ProductId = product.ProductId,
                NameProduct = product.NameProduct,
                Description = product.Description,
                Price = product.Price,
                SalePrice = product.SalePrice,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt,
                VendorId = product.VendorId,
                VendorName = product.Vendor?.VendorName ?? string.Empty,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                Images = product.Images?.Select(img => new ProductImageResponseTDO
                {
                    ProductImageId = img.ProductImageId,
                    ImageUrl = img.ImageUrl,
                    IsPrimary = img.IsPrimary
                }).ToList() ?? new List<ProductImageResponseTDO>()
            };
        }
    }
}
