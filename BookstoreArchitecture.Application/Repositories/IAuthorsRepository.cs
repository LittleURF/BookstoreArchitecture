using BookstoreArchitecture.Domain.Aggregates.AuthorAggregate;

namespace BookstoreArchitecture.Application.Repositories;

public interface IAuthorsRepository
{
    Task<Author?> GetAuthorAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Author>> GetAllAuthorsAsync(CancellationToken cancellationToken);
    Task AddAuthorAsync(Author author, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
