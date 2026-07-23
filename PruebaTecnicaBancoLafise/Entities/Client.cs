namespace PruebaTecnicaBancoLafise.Entities;

public class Client : AuditableEntity
{
    public int Id { get; set; }
    public string Identidad { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Genero { get; set; } = string.Empty;
    public decimal Ingresos { get; set; }

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
