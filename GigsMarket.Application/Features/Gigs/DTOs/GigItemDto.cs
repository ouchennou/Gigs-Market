namespace GigsMarket.Application.Features.Gigs.Dtos;

public class GigItemDto
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Status { get; set; }
    public int HelpPointsReward { get; set; }
    public Guid OwnerId { get; set; }
}
