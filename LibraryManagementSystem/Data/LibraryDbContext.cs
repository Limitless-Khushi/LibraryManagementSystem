using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    // Orchestrates database pipeline context connectivity mapping rows to strongly typed object models
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowerLog> BorrowerLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample bookstore array matrices rows automatically upon schema initialization execution
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# Architecture Guidelines", Author = "K Khushi Tiwari", ISBN = "978-1111", TotalCopies = 12 },
                new Book { Id = 2, Title = "Enterprise Cloud Platforms", Author = "Aniket Pandey", ISBN = "978-2222", TotalCopies = 8 }
            );
        }
    }
}