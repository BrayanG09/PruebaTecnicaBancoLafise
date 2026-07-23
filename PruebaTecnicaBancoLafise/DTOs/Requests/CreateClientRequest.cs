using System.ComponentModel.DataAnnotations;

namespace PruebaTecnicaBancoLafise.DTOs.Requests;

public class CreateClientRequest
{
    [Required(ErrorMessage = "La identidad del cliente es obligatoria.")]
    [RegularExpression(@"^\d{13}$",
        ErrorMessage = "La identidad debe contener exactamente 13 dígitos numéricos.")]
    public string Identidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio.")]
    [RegularExpression("^(Masculino|Femenino|Otro)$",
        ErrorMessage = "El sexo debe ser Masculino, Femenino u Otro.")]
    public string Sexo { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Los ingresos deben ser un valor mayor o igual a cero.")]
    public decimal Ingresos { get; set; }
}
