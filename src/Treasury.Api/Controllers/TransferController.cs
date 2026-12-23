using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Treasury.Api.Configuration;
using Treasury.Api.Errors;
using Treasury.Application.Transfers.Commands.CreateTransfer;
using Treasury.Contracts.Common;
using Treasury.Contracts.Transfers.CreateTransfer;

namespace Treasury.Api.Controllers;

[ApiController]
[Route("transfers")]
[Produces("application/json")]
public class TransferController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public TransferController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [EndpointSummary("Transfer funds between two internal accounts")]
    [EndpointDescription(ApiDescriptions.CREATE_TRANSFER)]
    [ProducesResponseType<CreateTransferResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateTransfer(
        [FromBody] CreateTransferRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateTransferCommand(
            request.OperationId,
            request.SourceAccountId,
            request.TargetAccountId,
            request.Amount,
            request.Currency,
            request.Fx);

        var result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            r => StatusCode(StatusCodes.Status201Created, _mapper.Map<CreateTransferResponse>(r.Transaction)),
            errors => throw new DomainException(errors));
    }
}
