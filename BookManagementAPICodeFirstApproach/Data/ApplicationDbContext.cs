using Microsoft.EntityFrameworkCore;
using BookManagementAPICodeFirstApproach.Entity.Model;

namespace BookManagementAPICodeFirstApproach.Data
{
    public class ApplicationDbContext : DbContext
    {
       public DbSet<Book> Books { get; set; }

       public DbSet<Author> Authors { get; set; }

       public DbSet<Customer> Customers { get; set; }

       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
       {

       }
    }
}
