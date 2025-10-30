using Bookora.Data;
using Bookora.DTOs;
using Bookora.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Bookora.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/Order
        [HttpPost("PlaceOrder")]
        public async Task<ActionResult<OrderDto>> PlaceOrder([FromBody] OrderCreateDto dto)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Lấy tất cả item trong giỏ của user
            var cartItems = await _context.Cart
                .Include(c => c.Book)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest("Giỏ hàng trống.");

            // Tính tổng tiền
            decimal finalAmount = cartItems.Sum(item =>
                (item.Book.DiscountPrice ?? item.Book.Price) * item.Quantity
            );

            // Tạo Order
            var order = new Order
            {
                UserId = userId,
                RecipientName = dto.RecipientName,
                RecipientPhone = dto.RecipientPhone,
                ShippingAddress = dto.ShippingAddress,
                Note = dto.Note ?? "",
                PaymentMethod = dto.PaymentMethod,
                OrderStatus = "Pending",
                PaymentStatus = "Unpaid",
                TotalAmount = cartItems.Sum(c => c.Book.Price * c.Quantity),
                DiscountAmount = cartItems.Sum(c => ((c.Book.Price - (c.Book.DiscountPrice ?? c.Book.Price)) * c.Quantity)),
                ShippingFee = 0,
                FinalAmount = finalAmount,
                CancellationReason = ""
            };

            _context.Order.Add(order);
            await _context.SaveChangesAsync();

            // Tạo OrderDetails
            var orderDetails = cartItems.Select(c => new OrderDetail
            {
                OrderId = order.OrderId,
                BookId = c.BookId,
                Quantity = c.Quantity,
                UnitPrice = c.Book.Price,
                Discount = c.Book.DiscountPrice.HasValue ? c.Book.Price - c.Book.DiscountPrice.Value : 0,
                TotalPrice = (c.Book.DiscountPrice ?? c.Book.Price) * c.Quantity
            }).ToList();

            _context.OrderDetail.AddRange(orderDetails);

            // Xóa giỏ hàng sau khi đặt
            _context.Cart.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            // Chuyển sang DTO trả về
            var orderDto = new OrderDto
            {
                OrderId = order.OrderId,
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                PaymentMethod = order.PaymentMethod,
                OrderStatus = order.OrderStatus,
                FinalAmount = order.FinalAmount,
                OrderDetails = orderDetails.Select(od => new OrderDetailDto
                {
                    BookId = od.BookId,
                    BookTitle = od.Book.Title,
                    BookCover = od.Book.CoverImageUrl,
                    Quantity = od.Quantity,
                    Price = od.UnitPrice,
                    DiscountPrice = od.UnitPrice - od.Discount
                }).ToList()
            };

            return Ok(orderDto);
        }
        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var orders = await _context.Order
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Book)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var result = orders.Select(o => new OrderDto
            {
                OrderId = o.OrderId,
                RecipientName = o.RecipientName,
                RecipientPhone = o.RecipientPhone,
                ShippingAddress = o.ShippingAddress,
                PaymentMethod = o.PaymentMethod,
                OrderStatus = o.OrderStatus,
                FinalAmount = o.FinalAmount,
                OrderDetails = o.OrderDetails.Select(od => new OrderDetailDto
                {
                    BookId = od.BookId,
                    BookTitle = od.Book.Title,
                    BookCover = od.Book.CoverImageUrl,
                    Quantity = od.Quantity,
                    Price = od.UnitPrice,
                    DiscountPrice = od.Discount
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var order = await _context.Order
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Book)
                .FirstOrDefaultAsync(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
                return NotFound();

            var result = new OrderDto
            {
                OrderId = order.OrderId,
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                PaymentMethod = order.PaymentMethod,
                OrderStatus = order.OrderStatus,
                FinalAmount = order.FinalAmount,
                OrderDetails = order.OrderDetails.Select(od => new OrderDetailDto
                {
                    BookId = od.BookId,
                    BookTitle = od.Book.Title,
                    BookCover = od.Book.CoverImageUrl,
                    Quantity = od.Quantity,
                    Price = od.UnitPrice,
                    DiscountPrice = od.Discount
                }).ToList()
            };

            return Ok(result);
        }
    }
}
