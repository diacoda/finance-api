namespace InvestmentPortfolio.Application.Services;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Mappers;
using InvestmentPortfolio.Domain.Entities;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repo;
    private readonly IAccountRepository _accounts;

    public TransactionService(
        ITransactionRepository repo,
        IAccountRepository accounts)
    {
        _repo = repo;
        _accounts = accounts;
    }

    /// <summary>
    /// Create a new transaction for an account
    /// </summary>
    public async Task<TransactionDto> CreateTransactionAsync(TransactionDto dto, CancellationToken ct = default)
    {
        // 1. Validate related account exists
        var account = await _accounts.GetByIdAsync(dto.AccountId, ct);
        if (account is null)
            throw new InvalidOperationException($"Account {dto.AccountId} not found.");

        // 2. Use factory method to create entity (validation + event inside)
        var entity = Transaction.Create(
            dto.AccountId,
            dto.Type,
            dto.Symbol!,
            dto.Quantity,
            dto.Price,
            dto.Fees,
            dto.Date.ToDateTime(new TimeOnly(0, 0, 0))
        );

        // 3. Persist transaction
        var created = await _repo.AddAsync(entity, ct);

        // 4. Return DTO
        return TransactionMapper.ToDto(created);
    }

    /// <summary>
    /// Get a single transaction by its ID
    /// </summary>
    public async Task<TransactionDto?> GetTransactionByIdAsync(int id, CancellationToken ct = default)
    {
        var tx = await _repo.GetByIdAsync(id, ct);
        return tx is null ? null : TransactionMapper.ToDto(tx);
    }

    /// <summary>
    /// Get all transactions for a given account
    /// </summary>
    public async Task<IEnumerable<TransactionDto>> GetTransactionsByAccountAsync(int accountId, CancellationToken ct = default)
    {
        var transactions = await _repo.GetByAccountAsync(accountId, ct);
        return transactions.Select(TransactionMapper.ToDto);
    }
}
