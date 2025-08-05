using GigsMarket.Domain.Events;

namespace GigsMarket.Domain.Entities;

public class User : Entity 
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public int HelpPoints { get; set; } = 5;

    private User() { }

    public User(string name)
    {
        Name = name;
        RaiseDomainEvent(new UserCreatedEvent(Id, Name));
    }
}