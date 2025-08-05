using GigsMarket.Domain.Enums;

namespace GigsMarket.Domain.Entities;

public class ApplicationToGigs
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid GigId { get; private set; }
    public Guid UserId { get; private set; }

    public ApplicationStatus Status { get; private set; } = ApplicationStatus.Pending;
    private ApplicationToGigs()
    {

    }

    public ApplicationToGigs(Guid gigId, Guid userId)
    {
        GigId = gigId;
        UserId = userId;
    }

    public void Accept() => Status = ApplicationStatus.Accepted;
    public void Reject() => Status = ApplicationStatus.Rejected;
    
}