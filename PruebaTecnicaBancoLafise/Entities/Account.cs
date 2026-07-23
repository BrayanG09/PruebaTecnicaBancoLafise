namespace PruebaTecnicaBancoLafise.Entities;

public class Account : AuditableEntity
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public decimal Saldo { get; set; }

    public Client Cliente { get; set; } = null!;
    public ICollection<Transaction> Transacciones { get; set; } = new List<Transaction>();
}
