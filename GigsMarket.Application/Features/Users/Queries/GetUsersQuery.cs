using GigsMarket.Domain.Entities;
using MediatR;
namespace GigsMarket.Application.Features.Users.Queries;
public record GetUsersQuery : IRequest<List<User>>;