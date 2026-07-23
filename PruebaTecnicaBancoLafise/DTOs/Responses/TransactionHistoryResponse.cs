namespace PruebaTecnicaBancoLafise.DTOs.Responses;

public class TransactionHistoryResponse
{
    public string AccountNumber { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public IReadOnlyList<TransactionResponse> Transactions { get; set; } = Array.Empty<TransactionResponse>();
}
