using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;

namespace GigsMarket.Infrastructure.Seed;

public static class DbInitializer
{
    public static void Seed(IApplicationDbContext context)
    {
        if (context.Users.Any()) return;

        var user = new User("Yassine");
        context.Add(user);

        var task = new GigItem("Pick up groceries", "Need milk and eggs", "Casablanca", user.Id, 5);
        context.Add(task);

        context.SaveChangesAsync(CancellationToken.None).Wait();
    }
}
