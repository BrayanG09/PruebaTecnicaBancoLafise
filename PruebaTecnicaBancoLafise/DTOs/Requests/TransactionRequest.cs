using System.ComponentModel.DataAnnotations;

namespace PruebaTecnicaBancoLafise.DTOs.Requests;

public class TransactionRequest
{
    [Required(ErrorMessage = "El número de cuenta es obligatorio.")]
    [StringLength(30, MinimumLength = 5, ErrorMessage = "El número de cuenta debe tener entre 5 y 30 caracteres.")]
    public string NumeroCuenta { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
    public decimal Monto { get; set; }
}
