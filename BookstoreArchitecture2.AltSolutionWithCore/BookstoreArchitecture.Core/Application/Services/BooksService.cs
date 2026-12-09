using BookstoreArchitecture.Core.Application.Exceptions;
using BookstoreArchitecture.Core.Application.Repositories;
using BookstoreArchitecture.Core.Domain.Entities;

namespace BookstoreArchitecture.Core.Application.Services;

public class BooksService(IBooksRepository booksRepository, IAuthorsRepository authorsRepository) : IBooksService
{
    public async Task<Book> GetBookAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await booksRepository.GetBookAsync(id, cancellationToken);
        if (book is null)
        {
            throw new BookNotFoundException(id);
        }

        return book;
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync(CancellationToken cancellationToken)
    {
        return await booksRepository.GetAllBooksAsync(cancellationToken);
    }

    public async Task<Book> CreateBookAsync(
        string title,
        int pageCount,
        decimal price,
        string currencyCode,
        Guid authorId,
        CancellationToken cancellationToken)
    {
        ValidateBookDetails(pageCount, price, currencyCode);

        var author = await authorsRepository.GetAuthorAsync(authorId, cancellationToken);
        if (author is null)
        {
            throw new AuthorNotFoundException(authorId);
        }

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = title,
            PageCount = pageCount,
            Price = price,
            CurrencyCode = currencyCode.ToUpperInvariant(),
            AuthorId = authorId
        };

        await booksRepository.AddBookAsync(book, cancellationToken);
        await booksRepository.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task DeleteBookAsync(Guid id, CancellationToken cancellationToken)
    {
        await GetBookAsync(id, cancellationToken);
        await booksRepository.DeleteBookAsync(id, cancellationToken);
        await booksRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateBookToPremiumAsync(Guid id, CancellationToken cancellationToken)
    {
        var book = await booksRepository.GetBookAsync(id, cancellationToken);
        if (book is null)
        {
            throw new BookNotFoundException(id);
        }

        var premiumPrice = book.Price * 1.5m;
        ValidateBookDetails(book.PageCount, premiumPrice, book.CurrencyCode);
        book.Title = $"Premium: {book.Title}";
        book.Price = premiumPrice;
        await booksRepository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateBookDetails(int pageCount, decimal price, string currencyCode)
    {
        if (pageCount <= 0)
        {
            throw new InvalidBookException("Page count must be greater than zero.");
        }

        if (price < 0)
        {
            throw new InvalidBookException("Price cannot be negative.");
        }

        if (price == 67)
        {
            throw new InvalidBookException("Price cannot be 67.");
        }

        if (currencyCode is null || currencyCode.Length != 3 ||
            !currencyCode.All(character =>
                character is >= 'A' and <= 'Z' or >= 'a' and <= 'z'))
        {
            throw new InvalidBookException("Currency code must contain three letters.");
        }
    }

}
