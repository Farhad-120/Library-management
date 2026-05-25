using Library_management.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace YourProjectName.Data
{
    // IdentityDbContext ব্যবহার করা হয়েছে যাতে Role-based Authentication সহজে হ্যান্ডেল করা যায়
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ডাটাবেস টেবিলগুলোর লিস্ট
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BookBorrow> BookBorrows { get; set; }
        public DbSet<Penalty> Penalties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // রিলেশনশিপ কনফিগারেশন (Fluent API)

            // Book এবং Author এর মধ্যে One-to-Many রিলেশন
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId);

            // Book এবং Category এর মধ্যে One-to-Many রিলেশন
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId);

            // BookBorrow এর সাথে User এবং Book এর রিলেশন
            modelBuilder.Entity<BookBorrow>()
                .HasOne(bb => bb.User)
                .WithMany(u => u.BorrowedBooks)
                .HasForeignKey(bb => bb.UserId);

            modelBuilder.Entity<BookBorrow>()
                .HasOne(bb => bb.Book)
                .WithMany()
                .HasForeignKey(bb => bb.BookId);

            // Penalty এবং BookBorrow এর মধ্যে One-to-One রিলেশন
            modelBuilder.Entity<Penalty>()
                .HasOne(p => p.BookBorrow)
                .WithOne()
                .HasForeignKey<Penalty>(p => p.BookBorrowId);
        }
    }
}