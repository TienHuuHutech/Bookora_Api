using Bookora.Data;
using Bookora.DTOs;
using Bookora.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bookora.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
        {
            var categories = await _context.Category
                .Include(c => c.SubCategories)
                .Where(c => c.ParentCategoryId == null)
                .ToListAsync();

            var result = categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                ParentCategoryId = c.ParentCategoryId,
                SubCategories = c.SubCategories.Select(sub => new CategoryDto
                {
                    CategoryId = sub.CategoryId,
                    CategoryName = sub.CategoryName,
                    ParentCategoryId = sub.ParentCategoryId
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var category = await _context.Category
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            var dto = new CategoryDto
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                ParentCategoryId = category.ParentCategoryId,
                SubCategories = category.SubCategories.Select(sub => new CategoryDto
                {
                    CategoryId = sub.CategoryId,
                    CategoryName = sub.CategoryName,
                    ParentCategoryId = sub.ParentCategoryId
                }).ToList()
            };

            return Ok(dto);
        }

        // =========================
        // 3️⃣ Tạo mới danh mục
        // =========================
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory(Category category)
        {
            // Kiểm tra nếu có parent ID không tồn tại
            if (category.ParentCategoryId.HasValue)
            {
                var parent = await _context.Category.FindAsync(category.ParentCategoryId.Value);
                if (parent == null)
                    return BadRequest("Parent category không tồn tại.");
            }

            _context.Category.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, category);
        }

        // =========================
        // 4️⃣ Cập nhật danh mục
        // =========================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category)
        {
            if (id != category.CategoryId)
                return BadRequest();

            var existing = await _context.Category.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.CategoryName = category.CategoryName;
            existing.ParentCategoryId = category.ParentCategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Category
                .Include(c => c.SubCategories)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            if (category.SubCategories != null && category.SubCategories.Any())
                return BadRequest("Không thể xóa danh mục có danh mục con.");

            _context.Category.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // =========================
        // 6️⃣ Lấy danh mục gốc (không có parent)
        // =========================
        [HttpGet("root")]
        public async Task<ActionResult<IEnumerable<Category>>> GetRootCategories()
        {
            var rootCategories = await _context.Category
                .Where(c => c.ParentCategoryId == null)
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    c.ParentCategoryId
                })
                .ToListAsync();

            return Ok(rootCategories);
        }
        // =========================
        // 7️⃣ Lấy sách theo danh mục
        // =========================
        [HttpGet("{id}/books")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooksByCategory(int id)
        {
            var category = await _context.Category
                .Include(c => c.BookCategories)
                .ThenInclude(bc => bc.Book)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            var books = category.BookCategories.Select(bc => new BookDto
            {
                BookId = bc.Book.BookId,
                Title = bc.Book.Title,
                Price = bc.Book.Price,
                DiscountPrice = bc.Book.DiscountPrice,
                CoverImageUrl = bc.Book.CoverImageUrl,
                SoldCount = bc.Book.SoldCount
            });

            return Ok(books);
        }
    }
}
