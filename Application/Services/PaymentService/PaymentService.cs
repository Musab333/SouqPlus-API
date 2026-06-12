using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.PaymentService.DTOs;
using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.PaymentService
{
    public class PaymentService : IPaymentService
    {
        private readonly IGenericRrepository<Payment> _paymentRepo;
        private readonly IGenericRrepository<Order> _orderRepo;
        private readonly ICurrentUserService _currentUserService;

        public PaymentService(
            IGenericRrepository<Payment> paymentRepo,
            IGenericRrepository<Order> orderRepo,
            ICurrentUserService currentUserService)
        {
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
            _currentUserService = currentUserService;
        }

        public async Task<GetPaymentResponseTDO> GetPaymentByOrderId(int orderId)
        {
            var userId = _currentUserService.UserId;
            var userRole = _currentUserService.Role;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var payment = await _paymentRepo.GetAll()
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);

            if (payment == null)
            {
                throw new Exception("Payment not found for this order.");
            }

            if (userRole != "Admin" && payment.Order.UserId != userId.Value)
            {
                throw new Exception("Access denied.");
            }

            return new GetPaymentResponseTDO
            {
                PaymentId = payment.PaymentId,
                OrderId = payment.OrderId,
                OrderNumber = payment.Order.OrderNumber,
                PaymentMethod = payment.PaymentMethod,
                TransactionId = payment.TransactionId,
                Amount = payment.Amount,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt
            };
        }

        public async Task UpdatePaymentStatus(int paymentId, UpdatePaymentStatusRequestTDO requestTDO)
        {
            var payment = await _paymentRepo.GetAll()
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.PaymentId == paymentId);

            if (payment == null)
            {
                throw new Exception("Payment not found.");
            }

            payment.Status = requestTDO.Status;
            if (!string.IsNullOrEmpty(requestTDO.TransactionId))
            {
                payment.TransactionId = requestTDO.TransactionId;
            }

            _paymentRepo.Update(payment);

            // Keep the Order's PaymentStatus in sync
            payment.Order.PaymentStatus = requestTDO.Status;
            _orderRepo.Update(payment.Order);

            await _paymentRepo.SaveChangesAsync();
            await _orderRepo.SaveChangesAsync();
        }

        public async Task<PaginationResponseDTO<GetPaymentResponseTDO>> GetAllPayments(GetPaymentsRequestTDO requestTDO)
        {
            var query = _paymentRepo.GetAll()
                .Include(p => p.Order)
                .AsQueryable();

            if (!string.IsNullOrEmpty(requestTDO.Status))
            {
                query = query.Where(p => p.Status.ToLower() == requestTDO.Status.ToLower());
            }

            if (!string.IsNullOrEmpty(requestTDO.SearchTerm))
            {
                query = query.Where(p => p.TransactionId.Contains(requestTDO.SearchTerm) || p.Order.OrderNumber.Contains(requestTDO.SearchTerm));
            }

            var count = await query.CountAsync();

            var items = await query
                .OrderByDescending(p => p.PaymentId)
                .Skip(requestTDO.PageIndex * requestTDO.PageSize)
                .Take(requestTDO.PageSize)
                .Select(p => new GetPaymentResponseTDO
                {
                    PaymentId = p.PaymentId,
                    OrderId = p.OrderId,
                    OrderNumber = p.Order.OrderNumber,
                    PaymentMethod = p.PaymentMethod,
                    TransactionId = p.TransactionId,
                    Amount = p.Amount,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return new PaginationResponseDTO<GetPaymentResponseTDO>
            {
                Items = items,
                Count = count
            };
        }
    }
}
