using System.ComponentModel.DataAnnotations;

namespace PruebaTecnicaBancoLafise.DTOs.Requests;

public class CreateAccountRequest
{
    [Required(ErrorMessage = "El identificador del cliente es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El identificador del cliente debe ser un número positivo.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "El número de cuenta es obligatorio.")]
    [StringLength(30, MinimumLength = 5, ErrorMessage = "El número de cuenta debe tener entre 5 y 30 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9\-]+$",
        ErrorMessage = "El número de cuenta solo puede contener letras, números y guiones.")]
    public string NumeroCuenta { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "El saldo inicial debe ser mayor o igual a cero.")]
    public decimal SaldoInicial { get; set; }
}
