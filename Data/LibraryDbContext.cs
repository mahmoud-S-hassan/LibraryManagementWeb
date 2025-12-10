using Microsoft.EntityFrameworkCore;
using LibraryManagementWeb.Models;

namespace LibraryManagementWeb.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<LoanRecord> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasKey(b => b.BookId);
            modelBuilder.Entity<Member>().HasKey(m => m.MemberId);
            modelBuilder.Entity<LoanRecord>().HasKey(l => l.LoanId);

            // Configure relationships
            modelBuilder.Entity<LoanRecord>()
                .HasOne(l => l.Book)
                .WithMany(b => b.LoanRecords)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanRecord>()
                .HasOne(l => l.Member)
                .WithMany(m => m.LoanRecords)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure decimal precision for Price
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasColumnType("decimal(10,2)");
        }
    }
}

