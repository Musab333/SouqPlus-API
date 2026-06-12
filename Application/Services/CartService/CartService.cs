using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.CartService.DTOs;
using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.CartService
{
    public class CartService : ICartService
    {
        private readonly IGenericRrepository<Cart> _cartRepo;
        private readonly IGenericRrepository<CartItem> _cartItemRepo;
        private readonly IGenericRrepository<Product> _productRepo;
        private readonly ICurrentUserService _currentUserService;

        public CartService(
            IGenericRrepository<Cart> cartRepo,
            IGenericRrepository<CartItem> cartItemRepo,
            IGenericRrepository<Product> productRepo,
            ICurrentUserService currentUserService)
        {
            _cartRepo = cartRepo;
            _cartItemRepo = cartItemRepo;
            _productRepo = productRepo;
            _currentUserService = currentUserService;
        }

        public async Task<GetCartResponseTDO> GetMyCart()
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var cart = await GetOrCreateCartInternal(userId.Value);

            var items = cart.Items.Select(item => new GetCartItemResponseTDO
            {
                CartItemId = item.CartItemId,
                ProductId = item.ProductId,
                ProductName = item.Product?.NameProduct ?? string.Empty,
                ImageUrl = item.Product?.ImageUrl ?? string.Empty,
                Quantity = item.Quantity,
                PriceSnapshot = item.PriceSnapshot,
                ItemTotal = item.Quantity * item.PriceSnapshot
            }).ToList();

            return new GetCartResponseTDO
            {
                CartId = cart.CartId,
                Items = items,
                TotalPrice = items.Sum(i => i.ItemTotal)
            };
        }

        public async Task AddToCart(AddToCartRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            if (requestTDO.Quantity <= 0)
            {
                throw new Exception("Quantity must be greater than zero.");
            }

            var product = await _productRepo.GetByIdAsync(requestTDO.ProductId);
            if (product == null)
            {
                throw new Exception("Product not found.");
            }

            if (product.IsActive == false)
            {
                throw new Exception("Product is not active.");
            }

            var cart = await GetOrCreateCartInternal(userId.Value);

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == requestTDO.ProductId);
            if (existingItem != null)
            {
                var newQuantity = existingItem.Quantity + requestTDO.Quantity;
                if (product.StockQuantity < newQuantity)
                {
                    throw new Exception($"Insufficient stock. Only {product.StockQuantity} items available in stock.");
                }

                existingItem.Quantity = newQuantity;
                existingItem.PriceSnapshot = product.Price; // Snap latest price
                _cartItemRepo.Update(existingItem);
            }
            else
            {
                if (product.StockQuantity < requestTDO.Quantity)
                {
                    throw new Exception($"Insufficient stock. Only {product.StockQuantity} items available in stock.");
                }

                var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = requestTDO.ProductId,
                    Quantity = requestTDO.Quantity,
                    PriceSnapshot = product.Price
                };
                await _cartItemRepo.InsertAsync(newItem);
            }

            await _cartItemRepo.SaveChangesAsync();
        }

        public async Task UpdateCartItem(int cartItemId, UpdateCartItemRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            if (requestTDO.Quantity <= 0)
            {
                throw new Exception("Quantity must be greater than zero.");
            }

            var cartItem = await _cartItemRepo.GetAll()
                .Include(i => i.Cart)
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.CartItemId == cartItemId);

            if (cartItem == null)
            {
                throw new Exception("Cart item not found.");
            }

            if (cartItem.Cart.UserId != userId.Value)
            {
                throw new Exception("Access denied.");
            }

            if (cartItem.Product.StockQuantity < requestTDO.Quantity)
            {
                throw new Exception($"Insufficient stock. Only {cartItem.Product.StockQuantity} items available in stock.");
            }

            cartItem.Quantity = requestTDO.Quantity;
            cartItem.PriceSnapshot = cartItem.Product.Price; // Snap latest price

            _cartItemRepo.Update(cartItem);
            await _cartItemRepo.SaveChangesAsync();
        }

        public async Task RemoveCartItem(int cartItemId)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var cartItem = await _cartItemRepo.GetAll()
                .Include(i => i.Cart)
                .FirstOrDefaultAsync(i => i.CartItemId == cartItemId);

            if (cartItem == null)
            {
                throw new Exception("Cart item not found.");
            }

            if (cartItem.Cart.UserId != userId.Value)
            {
                throw new Exception("Access denied.");
            }

            _cartItemRepo.Delete(cartItem);
            await _cartItemRepo.SaveChangesAsync();
        }

        public async Task ClearCart()
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var cart = await GetOrCreateCartInternal(userId.Value);

            foreach (var item in cart.Items)
            {
                _cartItemRepo.Delete(item);
            }

            await _cartItemRepo.SaveChangesAsync();
        }

        private async Task<Cart> GetOrCreateCartInternal(int userId)
        {
            var cart = await _cartRepo.GetAll()
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<CartItem>()
                };
                await _cartRepo.InsertAsync(cart);
                await _cartRepo.SaveChangesAsync();
            }

            return cart;
        }
    }
}
