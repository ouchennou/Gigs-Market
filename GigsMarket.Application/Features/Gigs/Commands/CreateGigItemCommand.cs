using MediatR;

namespace GigsMarket.Application.Features.Gigs.Commands;
public record CreateGigItemCommand (
    string Title, 
    string Description, 
    string Location, 
    Guid OwnerId, 
    int HelpPointsReward )  : IRequest<Guid>;