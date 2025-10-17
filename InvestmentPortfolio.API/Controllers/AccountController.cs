using Asp.Versioning;
using InvestmentPortfolio.API.Filters;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolio.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _service;
    public AccountController(IAccountService service) => _service = service;

    // GET: /api/v1/Account
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAccountsAsync(ct));

    // GET: /api/v1/Account/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDto>> Get(int id, CancellationToken ct)
    {
        var dto = await _service.GetAccountByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    // POST: /api/v1/Account
    [HttpPost]
    [Consumes("application/json")]
    [ServiceFilter(typeof(ValidateRequestFilter<CreateAccountRequest>))]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)] // if domain throws InvalidOperationException
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDto>> Create(
        [FromBody] CreateAccountRequest req,
        CancellationToken ct)
    {
        var dto = new AccountDto { Name = req.Name, Type = req.Type };
        var created = await _service.CreateAccountAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id, version = "1.0" }, created);
    }

    // PUT: /api/v1/Account/{id}
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ServiceFilter(typeof(ValidateRequestFilter<UpdateAccountRequest>))]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateAccountRequest req,
        CancellationToken ct)
    {
        var dto = new AccountDto { Id = id, Name = req.Name, Type = req.Type };
        var updated = await _service.UpdateAccountAsync(id, dto, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: /api/v1/Account/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAccountAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }

    // GET: /api/v1/Account/{accountId}/holdings
    [HttpGet("{accountId:int}/holdings")]
    [ProducesResponseType(typeof(IEnumerable<HoldingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<HoldingDto>>> GetHoldings(int accountId, CancellationToken ct) =>
        Ok(await _service.GetHoldingsByAccountAsync(accountId, ct));

    // POST: /api/v1/Account/{accountId}/holdings
    [HttpPost("{accountId:int}/holdings")]
    [Consumes("application/json")]
    [ServiceFilter(typeof(ValidateRequestFilter<AddHoldingRequest>))]
    [ProducesResponseType(typeof(HoldingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)] // if you map missing account to 404
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)] // current writer maps InvalidOperationException to 409
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<HoldingDto>> AddHolding(
        int accountId,
        [FromBody] AddHoldingRequest req,
        CancellationToken ct)
    {
        var created = await _service.AddHoldingAsync(accountId, req.Symbol, req.Quantity, ct);
        return CreatedAtAction(nameof(Get), new { id = accountId, version = "1.0" }, created);
    }

    // PUT: /api/v1/Account/{accountId}/holdings/{holdingId}
    [HttpPut("{accountId:int}/holdings/{holdingId:int}")]
    [Consumes("application/json")]
    [ServiceFilter(typeof(ValidateRequestFilter<UpdateHoldingRequest>))]
    [ProducesResponseType(typeof(HoldingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateHolding(
        int accountId,
        int holdingId,
        [FromBody] UpdateHoldingRequest req,
        CancellationToken ct)
    {
        var updated = await _service.UpdateHoldingAsync(accountId, holdingId, req.Symbol, req.Quantity, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    // DELETE: /api/v1/Account/{accountId}/holdings/{holdingId}
    [HttpDelete("{accountId:int}/holdings/{holdingId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveHolding(int accountId, int holdingId, CancellationToken ct)
    {
        var ok = await _service.RemoveHoldingAsync(accountId, holdingId, ct);
        return ok ? NoContent() : NotFound();
    }
}