namespace BookstoreArchitecture.Core.Domain.Entities;

public class Author
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
