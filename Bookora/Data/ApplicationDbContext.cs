using Bookora.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bookora.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Bookora.Models.Book> Book { get; set; } = default!;
        public DbSet<Bookora.Models.Category> Category { get; set; } = default!;
        public DbSet<Bookora.Models.Cart> Cart { get; set; } = default!;
        public DbSet<Bookora.Models.Order> Order { get; set; } = default!;
        public DbSet<Bookora.Models.OrderDetail> OrderDetail { get; set; } = default!;
    }
}
