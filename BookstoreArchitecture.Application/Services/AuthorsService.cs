using BookstoreArchitecture.Application.Exceptions;
using BookstoreArchitecture.Application.Models;
using BookstoreArchitecture.Application.Repositories;
using BookstoreArchitecture.Domain.Aggregates.AuthorAggregate;
using BookstoreArchitecture.Domain.Aggregates.BookAggregate;

namespace BookstoreArchitecture.Application.Services;

public class AuthorsService(IAuthorsRepository authorsRepository) : IAuthorsService
{
    public async Task<AuthorDto> GetAuthorAsync(Guid id, CancellationToken cancellationToken)
    {
        var author = await authorsRepository.GetAuthorAsync(id, cancellationToken);
        if (author is null)
        {
            throw new AuthorNotFoundException(id);
        }

        return ToDto(author);
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync(CancellationToken cancellationToken)
    {
        var authors = await authorsRepository.GetAllAuthorsAsync(cancellationToken);
        return authors.Select(ToDto);
    }

    public async Task<AuthorDto> CreateAuthorAsync(string firstName, string lastName, int age, CancellationToken cancellationToken)
    {
        var author = new Author(firstName, lastName, age);
        await authorsRepository.AddAuthorAsync(author, cancellationToken);
        await authorsRepository.SaveChangesAsync(cancellationToken);
        return ToDto(author);
    }

    private static AuthorDto ToDto(Author author) =>
        new(
            author.Id,
            author.FirstName,
            author.LastName,
            author.Age,
            author.Books.Select(ToBookDto).ToArray());

    private static BookDto ToBookDto(Book book) =>
        new(book.Id, book.Title, book.PageCount.Value, book.Price.Amount, book.Price.CurrencyCode, book.AuthorId);
}
