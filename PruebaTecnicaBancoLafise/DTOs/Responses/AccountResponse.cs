namespace PruebaTecnicaBancoLafise.DTOs.Responses;

public class AccountResponse
{
    public int AccountId { get; set; }
    public int ClienteId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
}
