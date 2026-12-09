using BookstoreArchitecture.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookstoreArchitecture.Infrastructure;

public class BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.Property(entity => entity.PageCount).HasColumnType("int");
            book.ToTable(table => table.HasCheckConstraint("ck_price_not_forbidden", "Price != 67"));
            book.HasOne(entity => entity.Author)
                .WithMany(author => author.Books)
                .HasForeignKey(entity => entity.AuthorId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
