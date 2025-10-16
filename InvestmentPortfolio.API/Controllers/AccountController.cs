namespace InvestmentPortfolio.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.DTOs;

[ApiController]
[Route("api/[controller]")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _service;
    public AccountController(IAccountService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAccountsAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AccountDto>> Get(int id, CancellationToken ct)
    {
        var dto = await _service.GetAccountByIdAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<AccountDto>> Create([FromBody] AccountDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAccountAsync(dto, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AccountDto dto, CancellationToken ct)
    {
        var updated = await _service.UpdateAccountAsync(id, dto, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAccountAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }

    // Holdings under the account resource (nice REST shape)
    [HttpGet("{accountId:int}/holdings")]
    public async Task<ActionResult<IEnumerable<HoldingDto>>> GetHoldings(int accountId, CancellationToken ct) =>
        Ok(await _service.GetHoldingsByAccountAsync(accountId, ct));

    [HttpPost("{accountId:int}/holdings")]
    public async Task<ActionResult<HoldingDto>> AddHolding(int accountId, [FromBody] HoldingDto dto, CancellationToken ct)
    {
        var created = await _service.AddHoldingAsync(accountId, dto.Symbol, dto.Quantity, ct);
        return CreatedAtAction(nameof(Get), new { id = accountId }, created);
    }

    [HttpPut("{accountId:int}/holdings/{holdingId:int}")]
    public async Task<IActionResult> UpdateHolding(int accountId, int holdingId, [FromBody] HoldingDto dto, CancellationToken ct)
    {
        var updated = await _service.UpdateHoldingAsync(accountId, holdingId, dto.Symbol, dto.Quantity, ct);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{accountId:int}/holdings/{holdingId:int}")]
    public async Task<IActionResult> RemoveHolding(int accountId, int holdingId, CancellationToken ct)
    {
        var ok = await _service.RemoveHoldingAsync(accountId, holdingId, ct);
        return ok ? NoContent() : NotFound();
    }
}