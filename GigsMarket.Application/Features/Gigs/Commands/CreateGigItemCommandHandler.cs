using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;
using MediatR;

namespace GigsMarket.Application.Features.Gigs.Commands;
public class CreateGigItemCommandHandler : IRequestHandler<CreateGigItemCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateGigItemCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateGigItemCommand request, CancellationToken cancellationToken)
    {
        var gigItem = new GigItem(
            request.Title, 
            request.Description, 
            request.Location, 
            request.OwnerId, 
            request.HelpPointsReward);
        _context.Add(gigItem);
        await _context.SaveChangesAsync(cancellationToken);
        return gigItem.Id;
    }
}