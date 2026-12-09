using BookstoreArchitecture.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookstoreArchitecture.Core.Application.Repositories
{
    public interface IBooksRepository
    {
        Task<Book?> GetBookAsync(Guid id, CancellationToken cancellationToken);
        Task<IEnumerable<Book>> GetAllBooksAsync(CancellationToken cancellationToken);
        Task AddBookAsync(Book book, CancellationToken cancellationToken);
        Task DeleteBookAsync(Guid id, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
