using GigsMarket.Application.Interfaces;
using GigsMarket.Application.Features.Gigs.Dtos;
using MediatR;
namespace GigsMarket.Application.Features.Gigs.Queries;

public class GetGigItemsQueryHandler : IRequestHandler<GetGigItemsQuery, List<GigItemDto>>
{
    private readonly IApplicationDbContext _context;

    public GetGigItemsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<List<GigItemDto>> Handle(GetGigItemsQuery request, CancellationToken cancellationToken)
    {
        return await Task.FromResult(
            _context.Gigs
                .Select(g => new GigItemDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    Description = g.Description,
                    Location = g.Location,
                    CreatedAt = g.CreatedAt,
                    Status = g.Status.ToString(),
                    HelpPointsReward = g.HelpPointsReward,
                    OwnerId = g.OwnerId
                })
                .ToList()
        );
    }
}