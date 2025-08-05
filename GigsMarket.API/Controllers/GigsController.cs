using MediatR;
using Microsoft.AspNetCore.Mvc;
using GigsMarket.Application.Features.Gigs.Commands;
using GigsMarket.Application.Features.Gigs.Queries;

namespace GigsMarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GigsController : ControllerBase
{
    private readonly IMediator _mediator;

    public GigsController(IMediator mediator)
    {
        _mediator = mediator;
    }
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateGig([FromBody] CreateGigItemCommand command)
    {
        var gigId = await _mediator.Send(command);
        return Ok(gigId);
    }

    [HttpGet]
    public async Task<ActionResult> GetGigs()
    {
        var gigs = await _mediator.Send(new GetGigItemsQuery());
        return Ok(gigs);
    }

    [HttpPut("{id}/complete")]
    public async Task<ActionResult> CompleteGig(Guid id)
    {
        var result = await _mediator.Send(new CompleteGigCommand(id));
        return result ? Ok(new { message = "Gig completed successfully" }) : NotFound();
    }
}