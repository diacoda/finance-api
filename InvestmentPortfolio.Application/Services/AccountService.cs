namespace InvestmentPortfolio.Application.Services;

using InvestmentPortfolio.Application.DTOs;
using InvestmentPortfolio.Application.Interfaces;
using InvestmentPortfolio.Application.Mappers;
using InvestmentPortfolio.Application.Features.Holdings.AddHolding;
using InvestmentPortfolio.Domain.ValueObjects;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repo;
    private readonly AddHoldingCommandHandler _addHoldingHandler;

    public AccountService(IAccountRepository repo, AddHoldingCommandHandler addHoldingHandler)
    {
        _repo = repo;
        _addHoldingHandler = addHoldingHandler;
    }

    public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync(CancellationToken ct = default) =>
        (await _repo.GetAllAsync(ct)).Select(AccountMapper.ToDto);

    public async Task<AccountDto?> GetAccountByIdAsync(int id, CancellationToken ct = default)
    {
        var account = await _repo.GetByIdAsync(id, ct);
        return account is null ? null : AccountMapper.ToDto(account);
    }

    public async Task<AccountDto> CreateAccountAsync(AccountDto dto, CancellationToken ct = default)
    {
        var entity = AccountMapper.ToEntity(dto);
        var created = await _repo.AddAsync(entity, ct);
        return AccountMapper.ToDto(created);
    }

    public async Task<AccountDto?> UpdateAccountAsync(int id, AccountDto dto, CancellationToken ct = default)
    {
        var account = await _repo.GetByIdAsync(id, ct);
        if (account is null) return null;

        // domain methods
        if (account.Name.Value != dto.Name)
            account.Rename(new AccountName(dto.Name));

        var newType = Enum.Parse<Domain.Enums.AccountType>(dto.Type);
        if (account.Type != newType) account.ChangeType(newType);

        var updated = await _repo.UpdateAsync(account, ct);
        return updated is null ? null : AccountMapper.ToDto(updated);
    }

    public Task<bool> DeleteAccountAsync(int id, CancellationToken ct = default) =>
        _repo.DeleteAsync(id, ct);

    public async Task<IEnumerable<HoldingDto>> GetHoldingsByAccountAsync(int accountId, CancellationToken ct = default)
    {
        var account = await _repo.GetByIdAsync(accountId, ct);
        return account?.Holdings.Select(HoldingMapper.ToDto) ?? Enumerable.Empty<HoldingDto>();
    }

    public async Task<HoldingDto> AddHoldingAsync(int accountId, string symbol, decimal quantity, CancellationToken ct = default)
    {
        // Delegate to CQRS handler (validation inside handler)
        var result = await _addHoldingHandler.Handle(
            new AddHoldingCommand(accountId, symbol, quantity), ct);

        return result;
    }

    public async Task<HoldingDto?> UpdateHoldingAsync(int accountId, int holdingId, string? symbol, decimal? quantity, CancellationToken ct = default)
    {
        var account = await _repo.GetByIdAsync(accountId, ct);
        if (account is null) return null;

        account.UpdateHolding(holdingId,
            symbol is null ? null : new Symbol(symbol),
            quantity is null ? null : new Quantity(quantity.Value));

        await _repo.SaveChangesAsync(ct);

        var updated = account.Holdings.FirstOrDefault(h => h.Id == holdingId);
        return updated is null ? null : HoldingMapper.ToDto(updated);
    }

    public async Task<bool> RemoveHoldingAsync(int accountId, int holdingId, CancellationToken ct = default)
    {
        var account = await _repo.GetByIdAsync(accountId, ct);
        if (account is null) return false;

        account.RemoveHolding(holdingId);
        await _repo.SaveChangesAsync(ct);
        return true;
    }
}
