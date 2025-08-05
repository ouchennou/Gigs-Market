using MediatR;

namespace GigsMarket.Domain.Events;

public abstract record DomainEvent : INotification
{
    public DateTime OccurredOn { get; protected init; } = DateTime.UtcNow;
    public Guid Id { get; protected init; } = Guid.NewGuid();
}

