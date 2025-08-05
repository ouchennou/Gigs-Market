using GigsMarket.Domain.Entities;

namespace GigsMarket.Application.Interfaces;

public interface IApplicationDbContext
{
    IQueryable<GigItem> Gigs { get; }
    IQueryable<User> Users { get; }
    
    void Add<T>(T entity) where T : class;
    void Update<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    Task<GigItem?> GetGigByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
}