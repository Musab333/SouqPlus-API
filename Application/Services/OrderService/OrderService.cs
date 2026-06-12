using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.OrderService.DTOs;
using Domain.Enitites;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRrepository<Order> _orderRepo;
        private readonly IGenericRrepository<OrderItem> _orderItemRepo;
        private readonly IGenericRrepository<Cart> _cartRepo;
        private readonly IGenericRrepository<CartItem> _cartItemRepo;
        private readonly IGenericRrepository<Product> _productRepo;
        private readonly IGenericRrepository<Address> _addressRepo;
        private readonly IGenericRrepository<Payment> _paymentRepo;
        private readonly IGenericRrepository<Vendor> _vendorRepo;
        private readonly ICurrentUserService _currentUserService;

        public OrderService(
            IGenericRrepository<Order> orderRepo,
            IGenericRrepository<OrderItem> orderItemRepo,
            IGenericRrepository<Cart> cartRepo,
            IGenericRrepository<CartItem> cartItemRepo,
            IGenericRrepository<Product> productRepo,
            IGenericRrepository<Address> addressRepo,
            IGenericRrepository<Payment> paymentRepo,
            IGenericRrepository<Vendor> vendorRepo,
            ICurrentUserService currentUserService)
        {
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _productRepo = productRepo;
            _addressRepo = addressRepo;
            _paymentRepo = paymentRepo;
            _vendorRepo = vendorRepo;
            _currentUserService = currentUserService;
        }

        public async Task<CheckoutResponseTDO> Checkout(CheckoutRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            // Get customer cart
            var cart = await _cartRepo.GetAll()
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId.Value);

            if (cart == null || !cart.Items.Any())
            {
                throw new Exception("Your cart is empty.");
            }

            // Verify address
            var address = await _addressRepo.GetByIdAsync(requestTDO.AddressId);
            if (address == null || address.UserId != userId.Value)
            {
                throw new Exception("Invalid shipping address.");
            }

            // Validate stock and active status
            foreach (var item in cart.Items)
            {
                if (item.Product == null || item.Product.IsActive == false)
                {
                    throw new Exception($"Product '{item.Product?.NameProduct ?? "Unknown"}' is no longer active.");
                }
                if (item.Product.StockQuantity < item.Quantity)
                {
                    throw new Exception($"Insufficient stock for '{item.Product.NameProduct}'. Only {item.Product.StockQuantity} available.");
                }
            }

            // Calculate fees
            var subtotal = cart.Items.Sum(i => i.Quantity * i.Product.Price);
            var shippingFee = 0.00M; // Set to 0.00M as per plan/settings
            var discount = 0.00M;
            var total = subtotal + shippingFee - discount;

            // Generate unique Order Number
            var orderNumber = $"ORD-{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}-{new Random().Next(1000, 9999)}";

            // Create Order
            var order = new Order
            {
                UserId = userId.Value,
                OrderNumber = orderNumber,
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                Discount = discount,
                Total = total,
                PaymentStatus = "Pending",
                OrderStatus = OrderStatusRole.Pending.ToString(),
                CreatedAt = DateTime.UtcNow
            };

            await _orderRepo.InsertAsync(order);
            await _orderRepo.SaveChangesAsync(); // Save to get OrderId

            // Create OrderItems and deduct stock
            var orderItems = new List<OrderItem>();
            foreach (var item in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceSnapshot = item.Product.Price,
                    Total = item.Quantity * item.Product.Price,
                    orderStatusRole = OrderStatusRole.Pending,
                    VendorId = item.Product.VendorId
                };

                // Deduct stock
                item.Product.StockQuantity -= item.Quantity;
                _productRepo.Update(item.Product);

                await _orderItemRepo.InsertAsync(orderItem);
                orderItems.Add(orderItem);
            }

            await _productRepo.SaveChangesAsync();
            await _orderItemRepo.SaveChangesAsync();

            // Create Payment record
            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = requestTDO.PaymentMethod,
                TransactionId = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper(),
                Amount = total,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepo.InsertAsync(payment);
            await _paymentRepo.SaveChangesAsync();

            // Clear cart items
            foreach (var item in cart.Items)
            {
                _cartItemRepo.Delete(item);
            }
            await _cartItemRepo.SaveChangesAsync();

            return new CheckoutResponseTDO
            {
                OrderId = order.OrderId,
                OrderNumber = order.OrderNumber,
                Total = order.Total
            };
        }

        public async Task<PaginationResponseDTO<GetOrderResponseTDO>> GetMyOrders(GetOrdersRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var query = _orderRepo.GetAll()
                .Include(o => o.Items)
                .Where(o => o.UserId == userId.Value)
                .AsQueryable();

            if (!string.IsNullOrEmpty(requestTDO.OrderStatus))
            {
                query = query.Where(o => o.OrderStatus.ToLower() == requestTDO.OrderStatus.ToLower());
            }

            if (!string.IsNullOrEmpty(requestTDO.SearchTerm))
            {
                query = query.Where(o => o.OrderNumber.Contains(requestTDO.SearchTerm));
            }

            var count = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.OrderId)
                .Skip(requestTDO.PageIndex * requestTDO.PageSize)
                .Take(requestTDO.PageSize)
                .Select(o => new GetOrderResponseTDO
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    Subtotal = o.Subtotal,
                    ShippingFee = o.ShippingFee,
                    Discount = o.Discount,
                    Total = o.Total,
                    PaymentStatus = o.PaymentStatus,
                    OrderStatus = o.OrderStatus,
                    CreatedAt = o.CreatedAt,
                    ItemsCount = o.Items.Count
                })
                .ToListAsync();

            return new PaginationResponseDTO<GetOrderResponseTDO>
            {
                Items = items,
                Count = count
            };
        }

        public async Task<GetOrderDetailsResponseTDO> GetOrderById(int orderId)
        {
            var userId = _currentUserService.UserId;
            var userRole = _currentUserService.Role;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var order = await _orderRepo.GetAll()
                .Include(o => o.User)
                    .ThenInclude(u => u.Addresses)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                throw new Exception("Order not found.");
            }

            if (userRole != "Admin" && order.UserId != userId.Value)
            {
                // Also check if the current user is a vendor who has items in this order
                var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId.Value);
                var isVendorItemOwner = vendor != null && order.Items.Any(i => i.VendorId == vendor.VendorId);
                
                if (!isVendorItemOwner)
                {
                    throw new Exception("Access denied.");
                }
            }

            // Get shipping address from user
            var mainAddress = order.User?.Addresses?.FirstOrDefault();

            return new GetOrderDetailsResponseTDO
            {
                OrderId = order.OrderId,
                OrderNumber = order.OrderNumber,
                Subtotal = order.Subtotal,
                ShippingFee = order.ShippingFee,
                Discount = order.Discount,
                Total = order.Total,
                PaymentStatus = order.PaymentStatus,
                OrderStatus = order.OrderStatus,
                CreatedAt = order.CreatedAt,
                ItemsCount = order.Items.Count,
                City = mainAddress?.City,
                Street = mainAddress?.Street,
                Building = mainAddress?.Building,
                Items = order.Items.Select(i => new GetOrderItemResponseTDO
                {
                    OrderItemId = i.OrderItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.NameProduct ?? "Unknown",
                    ImageUrl = i.Product?.ImageUrl ?? string.Empty,
                    Quantity = i.Quantity,
                    PriceSnapshot = i.PriceSnapshot,
                    Total = i.Total,
                    Status = i.orderStatusRole.ToString()
                }).ToList()
            };
        }

        public async Task<PaginationResponseDTO<GetVendorOrderItemResponseTDO>> GetVendorOrderItems(GetVendorOrderItemsRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId.Value);
            if (vendor == null)
            {
                throw new Exception("Logged in user is not registered as a vendor.");
            }

            var query = _orderItemRepo.GetAll()
                .Include(oi => oi.Order)
                    .ThenInclude(o => o.User)
                .Include(oi => oi.Product)
                .Where(oi => oi.VendorId == vendor.VendorId)
                .AsQueryable();

            if (requestTDO.OrderStatusRole.HasValue)
            {
                query = query.Where(oi => oi.orderStatusRole == requestTDO.OrderStatusRole.Value);
            }

            var count = await query.CountAsync();

            var items = await query
                .OrderByDescending(oi => oi.OrderItemId)
                .Skip(requestTDO.PageIndex * requestTDO.PageSize)
                .Take(requestTDO.PageSize)
                .Select(oi => new GetVendorOrderItemResponseTDO
                {
                    OrderItemId = oi.OrderItemId,
                    OrderId = oi.OrderId,
                    OrderNumber = oi.Order.OrderNumber,
                    CustomerName = oi.Order.User.Name,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.NameProduct,
                    ImageUrl = oi.Product.ImageUrl,
                    Quantity = oi.Quantity,
                    PriceSnapshot = oi.PriceSnapshot,
                    Total = oi.Total,
                    Status = oi.orderStatusRole.ToString()
                })
                .ToListAsync();

            return new PaginationResponseDTO<GetVendorOrderItemResponseTDO>
            {
                Items = items,
                Count = count
            };
        }

        public async Task UpdateOrderItemStatus(int orderItemId, UpdateOrderItemStatusRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var vendor = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId.Value);
            if (vendor == null)
            {
                throw new Exception("Logged in user is not registered as a vendor.");
            }

            var orderItem = await _orderItemRepo.GetAll()
                .Include(oi => oi.Order)
                .FirstOrDefaultAsync(oi => oi.OrderItemId == orderItemId);

            if (orderItem == null)
            {
                throw new Exception("Order item not found.");
            }

            if (orderItem.VendorId != vendor.VendorId)
            {
                throw new Exception("Access denied. You do not own this order item.");
            }

            orderItem.orderStatusRole = requestTDO.Status;
            _orderItemRepo.Update(orderItem);
            await _orderItemRepo.SaveChangesAsync();

            // Dynamic logic to update overall master order status based on its item statuses
            await RefreshMasterOrderStatus(orderItem.OrderId);
        }

        public async Task<PaginationResponseDTO<GetOrderResponseTDO>> GetAllOrders(GetOrdersRequestTDO requestTDO)
        {
            var query = _orderRepo.GetAll()
                .Include(o => o.Items)
                .AsQueryable();

            if (!string.IsNullOrEmpty(requestTDO.OrderStatus))
            {
                query = query.Where(o => o.OrderStatus.ToLower() == requestTDO.OrderStatus.ToLower());
            }

            if (!string.IsNullOrEmpty(requestTDO.SearchTerm))
            {
                query = query.Where(o => o.OrderNumber.Contains(requestTDO.SearchTerm) || o.User.Name.Contains(requestTDO.SearchTerm));
            }

            var count = await query.CountAsync();

            var items = await query
                .OrderByDescending(o => o.OrderId)
                .Skip(requestTDO.PageIndex * requestTDO.PageSize)
                .Take(requestTDO.PageSize)
                .Select(o => new GetOrderResponseTDO
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    Subtotal = o.Subtotal,
                    ShippingFee = o.ShippingFee,
                    Discount = o.Discount,
                    Total = o.Total,
                    PaymentStatus = o.PaymentStatus,
                    OrderStatus = o.OrderStatus,
                    CreatedAt = o.CreatedAt,
                    ItemsCount = o.Items.Count
                })
                .ToListAsync();

            return new PaginationResponseDTO<GetOrderResponseTDO>
            {
                Items = items,
                Count = count
            };
        }

        private async Task RefreshMasterOrderStatus(int orderId)
        {
            var order = await _orderRepo.GetAll()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null || !order.Items.Any()) return;

            // Determine order status based on items
            // If all items are Shipped -> Shipped
            // If all items are Delivered -> Delivered
            // If all items are Processing -> Processing
            // If mixed -> Processing (as long as not all are Pending)
            var statuses = order.Items.Select(i => i.orderStatusRole).Distinct().ToList();

            if (statuses.Count == 1)
            {
                order.OrderStatus = statuses[0].ToString();
            }
            else
            {
                if (statuses.Any(s => s == OrderStatusRole.Delivered || s == OrderStatusRole.Shipped || s == OrderStatusRole.Processing))
                {
                    order.OrderStatus = OrderStatusRole.Processing.ToString();
                }
                else
                {
                    order.OrderStatus = OrderStatusRole.Pending.ToString();
                }
            }

            _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();
        }
    }
}
