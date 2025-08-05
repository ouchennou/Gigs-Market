using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Events;
using GigsMarket.Domain.Entities;
using MediatR;

namespace GigsMarket.Application.Features.Gigs.EventHandlers;
public class GigCompletedEventHandler : INotificationHandler<GigCompletedEvent>
{
    private readonly IApplicationDbContext _context;

    public GigCompletedEventHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(GigCompletedEvent notification, CancellationToken cancellationToken)
    {
        User user = await _context.GetUserByIdAsync(notification.OwnerId, cancellationToken);

        if (user != null)
        {
            GigItem gig = await _context.GetGigByIdAsync(notification.GigId, cancellationToken);
            if (gig == null)
            {
                Console.WriteLine($"Gig not found: {notification.GigId}");
                return;
            }
            user.HelpPoints += gig.HelpPointsReward;
            await _context.SaveChangesAsync(cancellationToken);
            Console.WriteLine($"Help Points Updated: {user.HelpPoints}");
        }
    }
}