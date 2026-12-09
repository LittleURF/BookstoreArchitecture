namespace BookstoreArchitecture.Core.Application.Exceptions;

public sealed class AuthorNotFoundException : Exception
{
    public AuthorNotFoundException(Guid authorId)
        : base($"Author with ID '{authorId}' was not found.")
    {
        AuthorId = authorId;
    }

    public Guid AuthorId { get; }
}
