using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;

namespace PruebaTecnicaBancoLafise.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(TransactionRequest request); 
    Task<TransactionResponse> WithdrawAsync(TransactionRequest request);    

    Task<TransactionHistoryResponse> GetTransactionHistoryAsync(string accountNumber);
}
