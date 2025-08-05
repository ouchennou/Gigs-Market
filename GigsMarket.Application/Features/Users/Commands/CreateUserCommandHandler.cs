using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;
using MediatR;

namespace GigsMarket.Application.Features.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.Name);   
        _context.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        Console.WriteLine($"User created with ID: {user.Id}");

        return user.Id;
    }
}