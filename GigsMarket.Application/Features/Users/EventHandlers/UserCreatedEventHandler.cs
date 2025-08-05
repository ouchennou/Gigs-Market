using GigsMarket.Domain.Events;
using MediatR;

namespace GigsMarket.Application.Features.Users.EventHandlers;

public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    public Task Handle(UserCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($" Domain Event Triggered: UserCreatedEvent");
        Console.WriteLine($" User ID: {notification.UserId}");
        Console.WriteLine($" Name: {notification.UserName}");
            Console.WriteLine($" Created: {notification.OccurredOn:yyyy-MM-dd HH:mm:ss}");
        
        return Task.CompletedTask;
    }
}