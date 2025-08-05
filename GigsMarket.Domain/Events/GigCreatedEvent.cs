namespace GigsMarket.Domain.Events;

public record GigCreatedEvent(
    Guid GigId,
    string Title,
    Guid OwnerId,
    int HelpPointsReward,
    string Location) : DomainEvent;