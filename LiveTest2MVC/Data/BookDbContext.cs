using LiveTest2MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LiveTest2MVC.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}
