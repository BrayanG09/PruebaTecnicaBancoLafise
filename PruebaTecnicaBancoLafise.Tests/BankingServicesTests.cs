using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.Data;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.Exceptions;
using PruebaTecnicaBancoLafise.Services.Implementations;
using System.Security.Cryptography;

namespace PruebaTecnicaBancoLafise.Tests;

public class BankingServicesTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly BankingDbContext _context;
    private readonly ClientService _clientService;
    private readonly AccountService _accountService;
    private readonly TransactionService _transactionService;

    public BankingServicesTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<BankingDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new BankingDbContext(options);
        _context.Database.EnsureCreated();

        _clientService = new ClientService(_context);
        _accountService = new AccountService(_context);
        _transactionService = new TransactionService(_context);


    }

    [Fact]
    public async Task CreateClient_ShouldPersistClient_WhenIdentityIsUnique()
    {
        var identidad = GenerateIdentity();

        var client = await _clientService.CreateClientAsync(new CreateClientRequest
        {
            Identidad = identidad,
            Nombre = "Eludes Gonzales",
            FechaNacimiento = new DateTime(2000, 1, 12),
            Sexo = "Masculino",
            Ingresos = 18000m
        });

        Assert.True(client.ClientId > 0);
        Assert.Equal(identidad, client.Identidad);
        Assert.Equal("Eludes Gonzales", client.Name);
    }

    [Fact]
    public async Task CreateClient_ShouldThrow_WhenIdentityAlreadyExists()
    {
        var identidad = GenerateIdentity();

        await _clientService.CreateClientAsync(new CreateClientRequest
        {
            Identidad = identidad,
            Nombre = "Josue Alvarez",
            FechaNacimiento = new DateTime(2001, 4, 10),
            Sexo = "Masculino",
            Ingresos = 12000m
        });

        var exception = await Assert.ThrowsAsync<CustomException>(() =>
            _clientService.CreateClientAsync(new CreateClientRequest
            {
                Identidad = identidad,
                Nombre = "Lineth Alvarez",
                FechaNacimiento = new DateTime(2004, 8, 20),
                Sexo = "Femenino",
                Ingresos = 15000m
            }));

        Assert.Equal(ResponseCode.Api409ClientIdentityExists.Code, exception.ResponseCode.Code);
    }

    [Fact]
    public async Task GetClients_ShouldReturnActiveClients()
    {
        await _clientService.CreateClientAsync(new CreateClientRequest
        {
            Identidad = GenerateIdentity(),
            Nombre = "Brayan Alvarez",
            FechaNacimiento = new DateTime(2000, 1, 7),
            Sexo = "Masculino",
            Ingresos = 25000m
        });

        await _clientService.CreateClientAsync(new CreateClientRequest
        {
            Identidad = GenerateIdentity(),
            Nombre = "Ana Perez",
            FechaNacimiento = new DateTime(1995, 5, 15),
            Sexo = "Femenino",
            Ingresos = 18000m
        });

        var clients = await _clientService.GetClientsAsync();

        Assert.Equal(2, clients.Count);
        Assert.Equal("Ana Perez", clients[0].Name);
        Assert.Equal("Brayan Alvarez", clients[1].Name);
        Assert.All(clients, c => Assert.False(string.IsNullOrWhiteSpace(c.Identidad)));
    }

    [Fact]
    public async Task CreateAccount_ShouldPersistAccount_WhenClientExists()
    {
        var client = await CreateDefaultClientAsync();
        var accountNumber = GenerateAccountNumber();

        var account = await _accountService.CreateAccountAsync(new CreateAccountRequest
        {
            ClienteId = client.ClientId,
            NumeroCuenta = accountNumber,   
            SaldoInicial = 1500m
        });

        Assert.Equal(client.ClientId, account.ClienteId);
        Assert.Equal(accountNumber, account.AccountNumber); 
        Assert.True(account.AccountId > 0);    

    }

    [Fact]
    public async Task CreateAccount_ShouldThrow_WhenClientDoesNotExist()
    {
        var exception = await Assert.ThrowsAsync<CustomException>(() =>
            _accountService.CreateAccountAsync(new CreateAccountRequest
            {
                ClienteId = 999,
                NumeroCuenta = GenerateAccountNumber(),
                SaldoInicial = 100m 
            }));    


        Assert.Equal(ResponseCode.Api404Client.Code, exception.ResponseCode.Code);  
    }

    [Fact]
    public async Task CreateAccount_ShouldThrow_WhenAccountNumberAlreadyExists()
    {
        var numberAccount = GenerateAccountNumber();
        var client = await CreateDefaultClientAsync();  

        await _accountService.CreateAccountAsync(new CreateAccountRequest
        {   
            ClienteId = client.ClientId,
            NumeroCuenta = numberAccount,
            SaldoInicial = 100m 
        });

        var exception = await Assert.ThrowsAsync<CustomException>(() =>
        _accountService.CreateAccountAsync(new CreateAccountRequest
        {
            ClienteId = client.ClientId,
            NumeroCuenta = numberAccount, 
            SaldoInicial = 200m
        }));    

        Assert.Equal(ResponseCode.Api409AccountExists.Code, exception.ResponseCode.Code);
    }

    [Fact]
    public async Task DepositAndWithdraw_ShouldUpdateBalanceCorrectly()
    {
        var account = await CreateDefaultAccountAsync(1000m);

        var deposit = await _transactionService.DepositAsync(new TransactionRequest
        {
            NumeroCuenta = account.AccountNumber,
            Monto = 250m
        });

        var withdrawal = await _transactionService.WithdrawAsync(new TransactionRequest
        {
            NumeroCuenta = account.AccountNumber,    
            Monto = 150m
        }); 


        var balance = await _accountService.GetBalanceAsync(account.AccountNumber);  

        Assert.Equal(1250m, deposit.SubsequentBalance);
        Assert.Equal(1100m, withdrawal.SubsequentBalance);
        Assert.Equal(1100m, balance.Balance);
    }

    [Fact]
    public async Task Withdraw_ShouldThrow_WhenFundsAreInsufficient()
    {
        var account = await CreateDefaultAccountAsync(100m);

        var exception = await Assert.ThrowsAsync<CustomException>(() =>
            _transactionService.WithdrawAsync(new TransactionRequest
            {
                NumeroCuenta = account.AccountNumber,
                Monto = 150m
            }));    

        Assert.Equal(ResponseCode.Api400InsufficientFunds.Code, exception.ResponseCode.Code);   

        var balance = await _accountService.GetBalanceAsync(account.AccountNumber);  

        Assert.Equal(100m, balance.Balance);
    }

    [Fact]
    public async Task GetBalanceAndTransactionHistory_ShouldReturnExpectedSummary()
    {
        var account = await CreateDefaultAccountAsync(500m);

        await _transactionService.DepositAsync(new TransactionRequest
        {
            NumeroCuenta = account.AccountNumber,
            Monto = 200m
        }); 

        await _transactionService.WithdrawAsync(new TransactionRequest
        {
            NumeroCuenta = account.AccountNumber,
            Monto = 100m
        });

        var balance = await _accountService.GetBalanceAsync(account.AccountNumber);
        var history = await _transactionService.GetTransactionHistoryAsync(account.AccountNumber);

        Assert.Equal(600m, balance.Balance);
        Assert.Equal(600m, history.Balance);
        Assert.Equal(2, history.Transactions.Count);
        Assert.Equal("DEPOSITO", history.Transactions[0].TransactionType);
        Assert.Equal(700m, history.Transactions[0].SubsequentBalance);
        Assert.Equal("RETIRO", history.Transactions[1].TransactionType);
        Assert.Equal(600m, history.Transactions[1].SubsequentBalance);


    }

    [Fact]
    public async Task GetBalance_ShouldThrow_WhenAccountDoesNotExist()
    {
        var exception = await Assert.ThrowsAsync<CustomException>(() =>
            _accountService.GetBalanceAsync(GenerateAccountNumber()));

        Assert.Equal(ResponseCode.Api404Account.Code, exception.ResponseCode.Code);
    }

    private async Task<DTOs.Responses.ClientResponse> CreateDefaultClientAsync()
    {
        return await _clientService.CreateClientAsync(new CreateClientRequest
        {
            Identidad = GenerateIdentity(),
            Nombre = "Eludes Gonzales",
            FechaNacimiento = new DateTime(2000, 1, 12),
            Sexo = "Masculino",
            Ingresos = 18000m
        });
    }

    private async Task<DTOs.Responses.AccountResponse> CreateDefaultAccountAsync(decimal initialBalance)
    {
        var client = await CreateDefaultClientAsync();
        return await _accountService.CreateAccountAsync(new CreateAccountRequest
        {
            ClienteId = client.ClientId,
            NumeroCuenta = GenerateAccountNumber(),
            SaldoInicial = initialBalance
        });
    }

    private static string GenerateAccountNumber()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);

        ulong number = BitConverter.ToUInt64(bytes);
        return ((number % 9000000000000000UL) + 1000000000000000UL).ToString();
    }

    private static string GenerateIdentity()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);

        ulong number = BitConverter.ToUInt64(bytes);
        return ((number % 9000000000000UL) + 1000000000000UL).ToString();
    }


    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
