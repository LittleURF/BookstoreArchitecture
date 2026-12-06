using BookstoreArchitecture.Domain.Aggregates.BookAggregate;
using BookstoreArchitecture.Domain.Aggregates.AuthorAggregate;
using Microsoft.EntityFrameworkCore;

namespace BookstoreArchitecture.Infrastructure
{
    public class BookstoreDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }

        public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options): base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Book>(book =>
            {
                book.Property(book => book.PageCount)
                    .HasColumnType("int")
                    .HasConversion(pageCount => pageCount.Value, value => new PageCount(value));

                book.ComplexProperty(book => book.Price, price =>
                {
                    price.Property(p => p.Amount).HasColumnName("Price");
                    price.Property(p => p.CurrencyCode).HasColumnName("CurrencyCode");
                });


                book.ToTable(table => table.HasCheckConstraint("ck_price_not_forbidden", "Price != 67"));

                book.Ignore("DomainEvents");

                book.HasOne(book => book.Author)
                    .WithMany(author => author.Books)
                    .HasForeignKey(book => book.AuthorId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Author>(author =>
            {
                author.Ignore("DomainEvents");
            });





            base.OnModelCreating(modelBuilder);
        }
    }
}
