using BookstoreArchitecture.Api.Models;
using BookstoreArchitecture.Application.Services;
using ApplicationAuthorDto = BookstoreArchitecture.Application.Models.AuthorDto;
using ApplicationBookDto = BookstoreArchitecture.Application.Models.BookDto;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreArchitecture.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController(IAuthorsService authorsService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<AuthorDto> GetAuthor(Guid id, CancellationToken cancellationToken)
    {
        var author = await authorsService.GetAuthorAsync(id, cancellationToken);
        return ToApiDto(author);
    }

    [HttpGet]
    public async Task<IEnumerable<AuthorDto>> GetAllAuthors(CancellationToken cancellationToken)
    {
        var authors = await authorsService.GetAllAuthorsAsync(cancellationToken);
        return authors.Select(ToApiDto);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> CreateAuthor(
        CreateAuthorRequest request,
        CancellationToken cancellationToken)
    {
        var author = await authorsService.CreateAuthorAsync(
            request.FirstName,
            request.LastName,
            request.Age,
            cancellationToken);

        var response = ToApiDto(author);
        return CreatedAtAction(nameof(GetAuthor), new { id = response.Id }, response);
    }

    private static AuthorDto ToApiDto(ApplicationAuthorDto author) =>
        new(author.Id, author.FirstName, author.LastName, author.Age, author.Books.Select(ToApiBookDto));

    private static BookstoreArchitecture.Api.Models.BookDto ToApiBookDto(ApplicationBookDto book) =>
        new(book.Id, book.Title, book.PageCount, book.Price, book.CurrencyCode, book.AuthorId);
}
