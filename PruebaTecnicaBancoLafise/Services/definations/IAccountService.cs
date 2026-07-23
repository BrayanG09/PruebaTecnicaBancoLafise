using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;

namespace PruebaTecnicaBancoLafise.Services.Interfaces;

public interface IAccountService
{
    Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request);

    Task<BalanceResponse> GetBalanceAsync(string accountNumber);
}
