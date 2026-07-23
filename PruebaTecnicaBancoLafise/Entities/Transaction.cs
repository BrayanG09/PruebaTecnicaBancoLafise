namespace PruebaTecnicaBancoLafise.Entities;

public class Transaction : AuditableEntity
{
    public int Id { get; set; }
    public int CuentaId { get; set; }
    public string TipoTransaccion { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public decimal SaldoPosterior { get; set; }

    public Account Cuenta { get; set; } = null!;
}
