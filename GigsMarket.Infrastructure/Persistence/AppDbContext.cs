using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;
using GigsMarket.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GigsMarket.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    private readonly IMediator _mediator;

    public DbSet<GigItem> Gigs { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    IQueryable<GigItem> IApplicationDbContext.Gigs => Gigs.AsNoTracking();
    IQueryable<User> IApplicationDbContext.Users => Users.AsNoTracking();

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator) 
        : base(options) 
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    public async Task<GigItem?> GetGigByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Gigs.FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GigItem>(entity =>
        {
            entity.ToTable("Gigs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.OwnerId).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.HelpPointsReward).IsRequired();
            
            entity.Ignore(e => e.DomainEvents);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Ignore(e => e.DomainEvents);
        });
    }

    public void Add<T>(T entity) where T : class
    {
        Set<T>().Add(entity);
    }

    public void Update<T>(T entity) where T : class
    {
        Set<T>().Update(entity);
    }

    public void Remove<T>(T entity) where T : class
    {
        Set<T>().Remove(entity);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await DispatchDomainEvents();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private async Task DispatchDomainEvents()
    {
        var domainEntities = ChangeTracker
            .Entries<Entity>()
            .Where(x => x.Entity.DomainEvents.Any())
            .ToList();

        var domainEvents = domainEntities
            .SelectMany(x => x.Entity.DomainEvents)
            .ToList();

        domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
        {
            Console.WriteLine($"[DOMAIN EVENT] Publishing: {domainEvent.GetType().Name}");
            await _mediator.Publish(domainEvent, default);
        }
    }
}
