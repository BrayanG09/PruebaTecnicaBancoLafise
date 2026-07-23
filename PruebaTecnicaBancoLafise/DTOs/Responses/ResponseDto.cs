namespace PruebaTecnicaBancoLafise.DTOs.Responses;

public class ResponseDto<T>
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public T? Data { get; set; }
}
