using Bookora.Data;
using Bookora.DTOs;
using Bookora.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Bookora.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/Cart
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCart()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cartItems = await _context.Cart
                .Include(c => c.Book)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            var result = cartItems.Select(c => new CartItemDto
            {
                CartId = c.CartId,
                BookId = c.BookId,
                UserId = c.UserId,
                BookTitle = c.Book.Title,
                BookCover = c.Book.CoverImageUrl,
                Price = c.Book.Price,
                DiscountPrice = c.Book.DiscountPrice,
                Quantity = c.Quantity
            }).ToList();

            return Ok(result);
        }

        // POST: api/Cart
        [HttpPost]
        public async Task<ActionResult<CartItemDto>> AddToCart([FromBody] CartCreateDto dto)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Kiểm tra xem cart item đã tồn tại chưa
            var existing = await _context.Cart
                .Include(c => c.Book) // quan trọng: nạp Book để sử dụng DTO
                .FirstOrDefaultAsync(c => c.UserId == userId && c.BookId == dto.BookId);

            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
                await _context.SaveChangesAsync();

                var updatedDto = new CartItemDto
                {
                    CartId = existing.CartId,
                    BookId = existing.BookId,
                    UserId = existing.UserId,
                    BookTitle = existing.Book.Title,
                    BookCover = existing.Book.CoverImageUrl,
                    Price = existing.Book.Price,
                    DiscountPrice = existing.Book.DiscountPrice,
                    Quantity = existing.Quantity
                };

                return Ok(updatedDto);
            }

            // Tạo cart mới
            var cart = new Cart
            {
                BookId = dto.BookId,
                Quantity = dto.Quantity,
                UserId = userId,
                AddedDate = DateTime.Now
            };

            _context.Cart.Add(cart);
            await _context.SaveChangesAsync();

            // Lấy Book từ database
            var book = await _context.Book.FirstOrDefaultAsync(b => b.BookId == dto.BookId);
            if (book == null)
                return BadRequest("Sách không tồn tại");

            var cartDto = new CartItemDto
            {
                CartId = cart.CartId,
                BookId = cart.BookId,
                UserId = cart.UserId,
                BookTitle = book.Title,
                BookCover = book.CoverImageUrl,
                Price = book.Price,
                DiscountPrice = book.DiscountPrice,
                Quantity = cart.Quantity
            };

            return CreatedAtAction(nameof(GetCart), new { id = cart.CartId }, cartDto);
        }


        // PUT: api/Cart/5?quantity=2
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuantity(int id, [FromQuery] int quantity)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cartItem = await _context.Cart
                .FirstOrDefaultAsync(c => c.CartId == id && c.UserId == userId);

            if (cartItem == null)
                return NotFound();

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Cart/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveItem(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cartItem = await _context.Cart
                .FirstOrDefaultAsync(c => c.CartId == id && c.UserId == userId);

            if (cartItem == null)
                return NotFound();

            _context.Cart.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
