using Application.Generic_DTOs;
using Application.Services.PaymentService.DTOs;
using System.Threading.Tasks;

namespace Application.Services.PaymentService
{
    public interface IPaymentService
    {
        Task<GetPaymentResponseTDO> GetPaymentByOrderId(int orderId);
        Task UpdatePaymentStatus(int paymentId, UpdatePaymentStatusRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetPaymentResponseTDO>> GetAllPayments(GetPaymentsRequestTDO requestTDO);
    }
}
