using BookstoreArchitecture.Domain.Aggregates.BookAggregate;

namespace BookstoreArchitecture.Domain.Aggregates.AuthorAggregate;

public class Author : Entity, IAggregateRoot
{
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int Age { get; private set; }
    public ICollection<Book> Books { get; private set; } = new List<Book>();

#pragma warning disable CS8618
    private Author()
#pragma warning restore CS8618
    {
    }

    public Author(string firstName, string lastName, int age)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }
}
