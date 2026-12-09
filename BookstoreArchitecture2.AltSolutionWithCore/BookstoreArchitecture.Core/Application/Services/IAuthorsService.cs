using BookstoreArchitecture.Core.Domain.Entities;

namespace BookstoreArchitecture.Core.Application.Services;

public interface IAuthorsService
{
    Task<Author> GetAuthorAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Author>> GetAllAuthorsAsync(CancellationToken cancellationToken);
    Task<Author> CreateAuthorAsync(string firstName, string lastName, int age, CancellationToken cancellationToken);
}
