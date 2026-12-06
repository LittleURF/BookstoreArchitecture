using BookstoreArchitecture.Application.Models;

namespace BookstoreArchitecture.Application.Services;

public interface IAuthorsService
{
    Task<AuthorDto> GetAuthorAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync(CancellationToken cancellationToken);
    Task<AuthorDto> CreateAuthorAsync(string firstName, string lastName, int age, CancellationToken cancellationToken);
}
