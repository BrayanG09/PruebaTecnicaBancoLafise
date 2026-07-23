using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.Data;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Entities;
using PruebaTecnicaBancoLafise.Exceptions;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Services.Implementations;

public class AccountService : IAccountService
{
    private readonly BankingDbContext _context;

    public AccountService(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request)
    {
        var clientExists = await _context.Clients
            .AnyAsync(c => c.Id == request.ClienteId && c.Estado);

        if (!clientExists)
        {
            throw new CustomException(ResponseCode.Api404Client);
        }

        var accountNumber = request.NumeroCuenta.Trim();
        var accountExists = await _context.Accounts
            .AnyAsync(a => a.NumeroCuenta == accountNumber);

        if (accountExists)
        {
            throw new CustomException(ResponseCode.Api409AccountExists);
        }

        var account = new Account
        {
            ClienteId = request.ClienteId,
            NumeroCuenta = accountNumber,
            Saldo = request.SaldoInicial,
            CreadoPor = "system"
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        return new AccountResponse
        {
            AccountId = account.Id,
            ClienteId = account.ClienteId,
            AccountNumber = account.NumeroCuenta,
        };
    }

    public async Task<BalanceResponse> GetBalanceAsync(string accountNumber)
    {
        var account = await GetActiveAccountAsync(accountNumber);

        return new BalanceResponse
        {
            Balance = account.Saldo
        };
    }

    private async Task<Account> GetActiveAccountAsync(string accountNumber)
    {
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.NumeroCuenta == accountNumber.Trim() && a.Estado);

        if (account is null)
        {
            throw new CustomException(ResponseCode.Api404Account);
        }

        return account;
    }
}
