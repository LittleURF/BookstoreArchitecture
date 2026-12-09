namespace BookstoreArchitecture.Api.Models;

public sealed record CreateAuthorRequest(string FirstName, string LastName, int Age);
