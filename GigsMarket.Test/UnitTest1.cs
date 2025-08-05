using GigsMarket.Application.Features.Gigs.Commands;
using GigsMarket.Application.Interfaces;
using GigsMarket.Domain.Entities;
using FluentValidation;
using Moq;
using Xunit;

namespace GigsMarket.Test;

public class CreateGigItemCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _mockContext;
    private readonly CreateGigItemCommandHandler _handler;

    public CreateGigItemCommandHandlerTests()
    {
        _mockContext = new Mock<IApplicationDbContext>();
        _handler = new CreateGigItemCommandHandler(_mockContext.Object);
    }

    [Fact]
    public async Task Check_CreateGig_ValidCommand()
    {
        var command = new CreateGigItemCommand(
            "Gig Test",
            "Descption Test",
            "Test Location",
            Guid.NewGuid(),
            10
            );
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result);
        _mockContext.Verify(x => x.Add(It.IsAny<GigItem>()), Times.Once);
        _mockContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

    }

    [Theory]
    [InlineData("", "Description", "Location")]
    [InlineData("Title", "", "Location")]
    [InlineData("Title", "Description", "")]
    public async Task Check_InvalidCommand(string title, string description, string location)
    {
        var command = new CreateGigItemCommand(
            title,
            description,
            location,
            Guid.NewGuid(),
            10
        );

        await Assert.ThrowsAsync<ValidationException>(() =>
            _handler.Handle(command, CancellationToken.None));

    }
}