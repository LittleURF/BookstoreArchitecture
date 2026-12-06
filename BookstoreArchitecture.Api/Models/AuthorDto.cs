namespace BookstoreArchitecture.Api.Models;

public sealed record AuthorDto(
    Guid Id,
    string FirstName,
    string LastName,
    int Age,
    IEnumerable<BookDto> Books);
