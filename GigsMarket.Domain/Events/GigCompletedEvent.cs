namespace GigsMarket.Domain.Events;

public record GigCompletedEvent(
    Guid GigId,
    Guid OwnerId,
    string Title) : DomainEvent;