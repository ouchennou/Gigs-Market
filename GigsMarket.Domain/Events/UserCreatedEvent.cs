namespace GigsMarket.Domain.Events;

public record UserCreatedEvent(
    Guid UserId,
    string UserName) : DomainEvent;