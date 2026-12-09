namespace BookstoreArchitecture.Core.Domain.Entities;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public Guid? AuthorId { get; set; }
    public Author? Author { get; set; }
}
