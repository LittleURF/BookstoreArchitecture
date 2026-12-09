using BookstoreArchitecture.Core.Application.Repositories;
using BookstoreArchitecture.Core.Domain.Entities;

namespace BookstoreArchitecture.Infrastructure.Repositories;

public sealed class InMemoryBooksRepository : IBooksRepository
{
    private readonly List<Book> _books =
    [
        new Book { Id = Guid.NewGuid(), Title = "Domain-Driven Design", PageCount = 560, Price = 59.99m, CurrencyCode = "USD" },
        new Book { Id = Guid.NewGuid(), Title = "Clean Architecture", PageCount = 432, Price = 44.99m, CurrencyCode = "USD" },
        new Book { Id = Guid.NewGuid(), Title = "The Pragmatic Programmer", PageCount = 352, Price = 39.99m, CurrencyCode = "USD" }
    ];

    public Task<Book?> GetBookAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_books.FirstOrDefault(book => book.Id == id));
    }

    public Task<IEnumerable<Book>> GetAllBooksAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IEnumerable<Book>>(_books.ToArray());
    }

    public Task AddBookAsync(Book book, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _books.Add(book);
        return Task.CompletedTask;
    }

    public Task DeleteBookAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _books.RemoveAll(book => book.Id == id);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}
