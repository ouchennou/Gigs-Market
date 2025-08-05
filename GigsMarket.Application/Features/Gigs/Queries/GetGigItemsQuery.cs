using GigsMarket.Application.Features.Gigs.Dtos;
using MediatR;

namespace GigsMarket.Application.Features.Gigs.Queries;

public record GetGigItemsQuery : IRequest<List<GigItemDto>>;