using PruebaTecnicaBancoLafise.Catalogs;

namespace PruebaTecnicaBancoLafise.Exceptions;

public class CustomException : Exception
{
    public ResponseCode ResponseCode { get; }

    public CustomException(ResponseCode responseCode)
        : base(responseCode.Message)
    {
        ResponseCode = responseCode;
    }

    public CustomException(ResponseCode responseCode, string? description)
        : base(description ?? responseCode.Message)
    {
        ResponseCode = responseCode;
    }
}
