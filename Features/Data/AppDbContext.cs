using Microsoft.EntityFrameworkCore;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Data.Models.LibraryManagement.Models;

namespace LibraryManagement.Features.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Author> Author { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Return> Return { get; set; }
        public DbSet<Borrow> Borrow { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .Property(u => u.Roles)
                .HasConversion<string>();
        }
    }
}
