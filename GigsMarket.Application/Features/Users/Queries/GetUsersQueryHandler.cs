using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;
using MediatR;


namespace GigsMarket.Application.Features.Users.Queries;
public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<User>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<User>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await Task.FromResult(_context.Users.ToList());
    }
}