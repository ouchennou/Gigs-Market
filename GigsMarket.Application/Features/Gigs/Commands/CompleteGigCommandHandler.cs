using GigsMarket.Application.Interfaces;
using MediatR;

namespace GigsMarket.Application.Features.Gigs.Commands;
public class CompleteGigCommandHandler : IRequestHandler<CompleteGigCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public CompleteGigCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    public async Task<bool> Handle(CompleteGigCommand request, CancellationToken cancellationToken)
    {
        var gig = await _context.GetGigByIdAsync(request.GigId, cancellationToken);

        if (gig == null)
            return false;
        gig.MarkAsCompleted();
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}