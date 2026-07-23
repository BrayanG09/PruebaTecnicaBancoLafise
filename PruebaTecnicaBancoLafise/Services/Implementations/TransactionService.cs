using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.Data;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Entities;
using PruebaTecnicaBancoLafise.Exceptions;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Services.Implementations;

public class TransactionService : ITransactionService
{
    private readonly BankingDbContext _context;

    public TransactionService(BankingDbContext context)
    {
        _context = context;
    }

    public async Task<TransactionResponse> DepositAsync(TransactionRequest request)
    {
        var account = await GetActiveAccountAsync(request.NumeroCuenta);
        account.Saldo += request.Monto;
        account.ActualizadoPor = "system";

        var transaction = CreateTransaction(account, TransactionType.Deposit, request.Monto, account.Saldo);
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return MapTransaction(transaction);
    }

    public async Task<TransactionResponse> WithdrawAsync(TransactionRequest request)
    {
        var account = await GetActiveAccountAsync(request.NumeroCuenta);

        if (account.Saldo < request.Monto)
        {
            throw new CustomException(ResponseCode.Api400InsufficientFunds);
        }

        account.Saldo -= request.Monto;
        account.ActualizadoPor = "system";      

        var transaction = CreateTransaction(account, TransactionType.Withdrawal, request.Monto, account.Saldo);
        
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return MapTransaction(transaction);
    }

    public async Task<TransactionHistoryResponse> GetTransactionHistoryAsync(string accountNumber)
    {
        var account = await GetActiveAccountAsync(accountNumber);

        var transactions = await _context.Transactions
            .Where(t => t.CuentaId == account.Id && t.Estado)
            .OrderBy(t => t.FechaCreacion)
            .ThenBy(t => t.Id)
            .Select(t => new TransactionResponse
            {
                TransactionId = t.Id,
                TransactionType = t.TipoTransaccion,
                Monto = t.Monto,
                SubsequentBalance = t.SaldoPosterior,
                CreationDate = t.FechaCreacion
            })
            .ToListAsync();

        return new TransactionHistoryResponse
        {
            AccountNumber = account.NumeroCuenta,
            Balance = account.Saldo,
            Transactions = transactions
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

    private static Transaction CreateTransaction(
        Account account,
        string transactionType,
        decimal amount,
        decimal balanceAfter)
    {
        return new Transaction
        {
            CuentaId = account.Id,
            TipoTransaccion = transactionType,
            Monto = amount,
            SaldoPosterior = balanceAfter,
            CreadoPor = "system"
        };
    }

    private static TransactionResponse MapTransaction(Transaction transaction)
    {
        return new TransactionResponse
        {
            TransactionId = transaction.Id,
            TransactionType = transaction.TipoTransaccion,
            Monto = transaction.Monto,
            SubsequentBalance = transaction.SaldoPosterior,
            CreationDate = transaction.FechaCreacion
        };
    }
}
