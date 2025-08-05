using MediatR;

namespace GigsMarket.Application.Features.Gigs.Commands;
public record CompleteGigCommand(Guid GigId) : IRequest<bool>;