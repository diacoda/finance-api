using System.Diagnostics;
using System.Diagnostics.Metrics;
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
    private const string _controllerName = "AccountController";
    private readonly Counter<int> _accountsCreated;
    private readonly Histogram<double> _requestDuration;

    private readonly IAccountService _service;
    private readonly ILogger<AccountController> _logger;
    private readonly ActivitySource _activitySource;
    private readonly Meter _meter;
    public AccountController(
        IAccountService service,
        ILogger<AccountController> logger,
        ActivitySource activitySource,
        Meter meter)
    {
        _service = service;
        _logger = logger;
        _activitySource = activitySource;
        _meter = meter;
        _accountsCreated = _meter.CreateCounter<int>("accounts_created");
        _requestDuration = _meter.CreateHistogram<double>("request_duration_ms");
    }

    private async Task<T> TraceAndMeasure<T>(
        string activityName,
        Func<Activity?, Task<T>> action,
        Dictionary<string, object?>? tags = null)
    {
        using var activity = _activitySource.StartActivity(activityName);
        if (tags is not null)
        {
            foreach (var (k, v) in tags)
                activity?.SetTag(k, v);
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var result = await action(activity);
            activity?.SetStatus(ActivityStatusCode.Ok);
            return result;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            _logger.LogError(ex, "Error in {Activity}", activityName);
            throw;
        }
        finally
        {
            sw.Stop();
            _requestDuration.Record(sw.ElapsedMilliseconds,
                tags?.ToArray() ?? Array.Empty<KeyValuePair<string, object?>>());
        }
    }

    // GET: /api/v1/Account
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AccountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll(CancellationToken ct)
    {
        return await TraceAndMeasure(
            "GetAllAccounts",
            async activity =>
            {
                var result = await _service.GetAllAccountsAsync(ct);
                return Ok(result);
            },
            new Dictionary<string, object?>
            {
            { "component", _controllerName },
            { "activity", "GetAllAccounts" }
            });
    }

    /*
        // GET: /api/v1/Account
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AccountDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<AccountDto>>> GetAll2(CancellationToken ct)
        {
            string activityName = "GetAllAccounts";
            Dictionary<string, object?>? tags = new()
            {
                { "component", _controllerName },
                { "activity", activityName }
            };

            using var activity = _activitySource.StartActivity(activityName);
            if (tags is not null)
            {
                foreach (var (k, v) in tags)
                    activity?.SetTag(k, v);
            }

            var sw = Stopwatch.StartNew();
            try
            {
                var result = await _service.GetAllAccountsAsync(ct);
                activity?.SetStatus(ActivityStatusCode.Ok);
                return Ok(result);
            }
            catch (Exception ex)
            {
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
                _logger.LogError(ex, "Error in {Activity}", activityName);
                throw;
            }
            finally
            {
                sw.Stop();
                _requestDuration.Record(sw.ElapsedMilliseconds, tags?.ToArray() ?? Array.Empty<KeyValuePair<string, object?>>());
            }

        }
    */

    // GET: /api/v1/Account/{id}
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDto>> Get(int id, CancellationToken ct)
    {
        using var activity = _activitySource.StartActivity("GetAccountById");

        // Add contextual tags to enrich trace data
        activity?.SetTag("account.id", id);
        activity?.SetTag("component", "AccountController");

        var dto = await _service.GetAccountByIdAsync(id, ct);
        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Account not found");
            return NotFound();
        }

        activity?.SetStatus(ActivityStatusCode.Ok);
        return Ok(dto);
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
        using var activity = _activitySource.StartActivity("CreateAccount");
        activity?.SetTag("account.name", req.Name);
        activity?.SetTag("account.type", req.Type);
        activity?.SetTag("component", _controllerName);

        var stopwatch = Stopwatch.StartNew();

        var dto = new AccountDto { Name = req.Name, Type = req.Type };
        var created = await _service.CreateAccountAsync(dto, ct);

        stopwatch.Stop();
        _requestDuration.Record(stopwatch.ElapsedMilliseconds);
        _accountsCreated.Add(1);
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
        using var activity = _activitySource.StartActivity("UpdateAccount");
        activity?.SetTag("account.name", req.Name);
        activity?.SetTag("account.type", req.Type);
        activity?.SetTag("component", "AccountController");

        var stopwatch = Stopwatch.StartNew();
        var dto = new AccountDto { Id = id, Name = req.Name, Type = req.Type };
        var updated = await _service.UpdateAccountAsync(id, dto, ct);

        stopwatch.Stop();
        _requestDuration.Record(stopwatch.ElapsedMilliseconds);

        if (updated is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Account not found");
            return NotFound();
        }

        activity?.SetStatus(ActivityStatusCode.Ok);
        return Ok(updated);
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