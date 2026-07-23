namespace PruebaTecnicaBancoLafise.Entities;

public abstract class AuditableEntity
{
    public bool Estado { get; set; } = true;
    public string CreadoPor { get; set; } = "system";
    public string? ActualizadoPor { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaActualizacion { get; set; }
}
