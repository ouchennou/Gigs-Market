using GigsMarket.Domain.Enums;
using GigsMarket.Domain.Events;

namespace GigsMarket.Domain.Entities;

public class GigItem : Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public Guid OwnerId { get; private set; }
    public GigStatus Status { get; private set; } = GigStatus.Open;
    public int HelpPointsReward { get; private set; }

    private GigItem() { }

    public GigItem(string title, string description, string location, Guid userId, int helpPointsReward)
    {
        Title = title;
        Description = description;
        Location = location;
        OwnerId = userId;
        HelpPointsReward = helpPointsReward;
        CreatedAt = DateTime.UtcNow;
        RaiseDomainEvent(new GigCreatedEvent(Id, Title, OwnerId, HelpPointsReward, Location));
    }

    public void MarkAsCompleted()
    {
        if (Status == GigStatus.Completed)
            throw new InvalidOperationException("Gig is already completed");

        Status = GigStatus.Completed;
        RaiseDomainEvent(new GigCompletedEvent(Id, OwnerId, Title));
    }
}