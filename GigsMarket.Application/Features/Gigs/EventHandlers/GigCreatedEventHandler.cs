using GigsMarket.Domain.Events;
using MediatR;

namespace GigsMarket.Application.Features.Gigs.EventHandlers;

public class GigCreatedEventHandler : INotificationHandler<GigCreatedEvent>
{
    public Task Handle(GigCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"  Domain Event Triggered: GigCreatedEvent");
        
        return Task.CompletedTask;
    }
}