using System.Net;

namespace PruebaTecnicaBancoLafise.Catalogs;

public sealed class ResponseCode
{
    public string Code { get; } 
    public string Message { get; }
    public string Description { get; }
    public HttpStatusCode HttpStatus { get; }  
    

    private ResponseCode(string code, string message, string description, HttpStatusCode httpStatus)
    {
        Code = code;
        Message = message;
        Description = description;
        HttpStatus = httpStatus;    
    }

    public static readonly ResponseCode Api200 = new(
        "API_200",
        "Operación exitosa",
        "La solicitud se procesó correctamente.",
        HttpStatusCode.OK);

    public static readonly ResponseCode Api201 = new(
        "API_201",
        "Recurso creado",
        "El recurso se creó correctamente.",
        HttpStatusCode.Created);

    public static readonly ResponseCode Api400 = new(
        "API_400",
        "Solicitud inválida",
        "Los parámetros enviados no cumplen con las validaciones requeridas.",
        HttpStatusCode.BadRequest);

    public static readonly ResponseCode Api404Client = new(
        "API_7000",
        "Cliente no encontrado",
        "El identificador del cliente proporcionado no existe en el sistema.",
        HttpStatusCode.NotFound);

    public static readonly ResponseCode Api404Account = new(
        "API_7001",
        "Cuenta no encontrada",
        "El número de cuenta proporcionado no existe en el sistema.",   
        HttpStatusCode.NotFound);


    public static readonly ResponseCode Api409ClientIdentityExists = new(
        "API_7002",
        "Identidad duplicada",
        "Ya existe un cliente registrado con la identidad indicada.",
        HttpStatusCode.Conflict);

    public static readonly ResponseCode Api409AccountExists = new(
        "API_7003",
        "Número de cuenta duplicado",
        "Ya existe una cuenta bancaria registrada con el número de cuenta indicado.",
        HttpStatusCode.Conflict);


    public static readonly ResponseCode Api400InsufficientFunds = new(
        "API_7004",
        "Fondos insuficientes",
        "El saldo de la cuenta no es suficiente para realizar el retiro solicitado.",
        HttpStatusCode.BadRequest);


    public static readonly ResponseCode Api500 = new(
        "API_500",  
        "Error interno del servidor",
        "Ocurrió un error inesperado al procesar la solicitud.",
        HttpStatusCode.InternalServerError);
}
