using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.Contexts
{
    public class ApplicationDbContext : BaseDbContext
    {
        public ApplicationDbContext(DbContextOptions<BaseDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("Books");
                entity.HasIndex(e => e.ISBN).IsUnique();
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Author).IsRequired();
            });

            modelBuilder.Entity<BookCopy>(entity =>
            {
                entity.ToTable("BookCopies");
                entity.Property(x => x.CopyNumber).IsRequired();
                entity.HasIndex(x => new { x.BookId, x.CopyNumber }).IsUnique();
                entity.HasOne(bc => bc.Book)
                      .WithMany(b => b.BookCopies)
                      .HasForeignKey(bc => bc.BookId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Loan>(entity =>
            {
                entity.ToTable("Loans");
                entity.HasOne(l => l.BookCopy)
                      .WithMany()
                      .HasForeignKey(l => l.BookCopyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
