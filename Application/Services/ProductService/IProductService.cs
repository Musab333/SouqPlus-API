using Application.Generic_DTOs;
using Application.Services.ProductService.DTOs;
using System.Threading.Tasks;

namespace Application.Services.ProductService
{
    public interface IProductService
    {
        Task CreateProduct(CreateProductRequestTDO requestTDO);
        Task UpdateProduct(int id, UpdateProductRequestTDO requestTDO);
        Task DeleteProduct(int id);
        Task<GetProductResponseTDO> GetProductById(int id);
        Task<PaginationResponseDTO<GetProductResponseTDO>> GetAllProducts(GetProductsRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetProductResponseTDO>> GetMyProducts(GetProductsRequestTDO requestTDO);
        Task AddProductImage(int productId, AddProductImageRequestTDO requestTDO);
        Task DeleteProductImage(int imageId);
    }
}
