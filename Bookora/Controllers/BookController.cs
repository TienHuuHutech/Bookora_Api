using Bookora.Data;
using Bookora.DTOs;
using Bookora.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Bookora.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Book
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBook()
        {
            return await _context.Book.ToListAsync();
        }

        // GET: api/Book/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDetailDto>> GetBookDetail(int id)
        {
            var book = await _context.Book
                .Where(b => b.BookId == id)
                .Select(b => new BookDetailDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Isbn = b.ISBN,
                    Description = b.Description,
                    PageCount = b.PageCount,
                    PublicationYear = b.PublicationYear,
                    Price = b.Price,
                    DiscountPrice = b.DiscountPrice,
                    StockQuantity = b.StockQuantity,
                    CoverImageUrl = b.CoverImageUrl,
                    BookFormat = b.BookFormat,
                    Dimensions = b.Dimensions,
                    SoldCount = b.SoldCount,
                    PublisherName = b.Publisher != null ? b.Publisher.PublisherName : null, 
                    Authors = b.BookAuthors
                        .Select(ba => new AuthorDto
                        {
                            AuthorId = ba.Author.AuthorId,
                            Name = ba.Author.AuthorName,
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (book == null)
                return NotFound();

            return book;
        }


        // PUT: api/Book/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, Book book)
        {
            if (id != book.BookId)
            {
                return BadRequest();
            }

            _context.Entry(book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Book
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(Book book)
        {
            _context.Book.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBook", new { id = book.BookId }, book);
        }

        // DELETE: api/Book/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            _context.Book.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.BookId == id);
        }
    }
}
