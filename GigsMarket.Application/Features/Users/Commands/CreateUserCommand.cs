using MediatR;

namespace GigsMarket.Application.Features.Users.Commands;

public record CreateUserCommand(string Name) : IRequest<Guid>;