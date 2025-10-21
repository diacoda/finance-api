using System.Diagnostics;
using System.Diagnostics.Metrics;
using Asp.Versioning;
using InvestmentPortfolio.Application.Contracts.Requests;
using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.API.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvestmentPortfolio.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class TransactionsController : ControllerBase
{
    private const string _controllerName = "TransactionsController";
    private readonly Histogram<double> _requestDuration;
    private readonly ITransactionService _service;
    private readonly ILogger<TransactionsController> _logger;
    private readonly ActivitySource _activitySource;
    private readonly Meter _meter;

    public TransactionsController(
        ITransactionService service,
        ILogger<TransactionsController> logger,
        ActivitySource activitySource,
        Meter meter)
    {
        _service = service;
        _logger = logger;
        _activitySource = activitySource;
        _meter = meter;
        _requestDuration = _meter.CreateHistogram<double>("request_duration_ms");
    }

    private async Task<T> TraceAndMeasure<T>(
        string activityName,
        Func<Activity?, Task<T>> action,
        Dictionary<string, object?>? tags = null)
    {
        using var activity = _activitySource.StartActivity(activityName);
        if (tags is not null)
            foreach (var (k, v) in tags) activity?.SetTag(k, v);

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

    /// <summary>
    /// Create a new transaction (buy/sell/dividend/transfer).
    /// Client should send Idempotency-Key header to ensure safe retries.
    /// </summary>
    [HttpPost]
    [Consumes("application/json")]
    [ServiceFilter(typeof(ValidateRequestFilter<CreateTransactionRequest>))]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionDto>> Create(
        [FromBody] CreateTransactionRequest req,
        CancellationToken ct)
    {
        using var activity = _activitySource.StartActivity("CreateTransaction");
        activity?.SetTag("account.id", req.AccountId);
        activity?.SetTag("transaction.type", req.Type);
        activity?.SetTag("component", _controllerName);

        var created = await _service.CreateTransactionAsync(new TransactionDto
        {
            AccountId = req.AccountId,
            Type = req.Type,
            Symbol = req.Symbol ?? string.Empty,
            Quantity = req.Quantity,
            Price = req.Price,
            Fees = req.Fees,
            Date = DateOnly.FromDateTime(req.OccurredAt)
        }, ct);
        return CreatedAtAction(
            nameof(GetById),              // action name that retrieves by ID
            new { id = created.Id, version = "1.0" }, // route values
            created                        // response body
        );
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionDto>> GetById(int id, CancellationToken ct)
    {
        using var activity = _activitySource.StartActivity("GetTransactionById");
        activity?.SetTag("transaction.id", id);
        activity?.SetTag("component", _controllerName);

        var dto = await _service.GetTransactionByIdAsync(id, ct);
        if (dto is null)
        {
            activity?.SetStatus(ActivityStatusCode.Error, "Transaction not found");
            return NotFound(new ProblemDetails { Title = "Transaction not found" });
        }

        return Ok(dto);
    }

    // Additional endpoints (by account, list, delete) can follow same pattern.
}
