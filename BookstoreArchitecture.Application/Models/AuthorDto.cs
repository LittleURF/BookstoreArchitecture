namespace BookstoreArchitecture.Application.Models;

public record AuthorDto(
    Guid Id,
    string FirstName,
    string LastName,
    int Age,
    IEnumerable<BookDto> Books);
