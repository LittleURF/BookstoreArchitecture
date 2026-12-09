using BookstoreArchitecture.Core.Application.Exceptions;
using BookstoreArchitecture.Core.Application.Repositories;
using BookstoreArchitecture.Core.Domain.Entities;

namespace BookstoreArchitecture.Core.Application.Services;

public class AuthorsService(IAuthorsRepository authorsRepository) : IAuthorsService
{
    public async Task<Author> GetAuthorAsync(Guid id, CancellationToken cancellationToken)
    {
        var author = await authorsRepository.GetAuthorAsync(id, cancellationToken);
        if (author is null)
        {
            throw new AuthorNotFoundException(id);
        }

        return author;
    }

    public async Task<IEnumerable<Author>> GetAllAuthorsAsync(CancellationToken cancellationToken)
    {
        return await authorsRepository.GetAllAuthorsAsync(cancellationToken);
    }

    public async Task<Author> CreateAuthorAsync(
        string firstName,
        string lastName,
        int age,
        CancellationToken cancellationToken)
    {
        var author = new Author
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Age = age
        };

        await authorsRepository.AddAuthorAsync(author, cancellationToken);
        await authorsRepository.SaveChangesAsync(cancellationToken);
        return author;
    }
}
