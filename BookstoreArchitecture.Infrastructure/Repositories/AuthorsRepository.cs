using BookstoreArchitecture.Application.Repositories;
using BookstoreArchitecture.Domain.Aggregates.AuthorAggregate;
using Microsoft.EntityFrameworkCore;

namespace BookstoreArchitecture.Infrastructure.Repositories;

public class AuthorsRepository(BookstoreDbContext dbContext) : IAuthorsRepository
{
    public async Task<Author?> GetAuthorAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Authors
            .Include(author => author.Books)
            .SingleOrDefaultAsync(author => author.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Author>> GetAllAuthorsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Authors
            .Include(author => author.Books)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAuthorAsync(Author author, CancellationToken cancellationToken)
    {
        await dbContext.Authors.AddAsync(author, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
