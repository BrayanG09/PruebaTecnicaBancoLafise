namespace PruebaTecnicaBancoLafise.DTOs.Responses;

public class TransactionResponse
{
    public int TransactionId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public decimal SubsequentBalance { get; set; }
    public DateTime CreationDate { get; set; }
}
