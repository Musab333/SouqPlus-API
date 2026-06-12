using Application.Generic_DTOs;
using Application.Services.OrderService.DTOs;
using System.Threading.Tasks;

namespace Application.Services.OrderService
{
    public interface IOrderService
    {
        Task<CheckoutResponseTDO> Checkout(CheckoutRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetOrderResponseTDO>> GetMyOrders(GetOrdersRequestTDO requestTDO);
        Task<GetOrderDetailsResponseTDO> GetOrderById(int orderId);
        Task<PaginationResponseDTO<GetVendorOrderItemResponseTDO>> GetVendorOrderItems(GetVendorOrderItemsRequestTDO requestTDO);
        Task UpdateOrderItemStatus(int orderItemId, UpdateOrderItemStatusRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetOrderResponseTDO>> GetAllOrders(GetOrdersRequestTDO requestTDO);
    }
}
