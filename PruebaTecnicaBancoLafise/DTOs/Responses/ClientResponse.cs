namespace PruebaTecnicaBancoLafise.DTOs.Responses;

public class ClientResponse
{
    public int ClientId { get; set; }
    public string Identidad { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime Birthdate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public decimal Income { get; set; }
}
