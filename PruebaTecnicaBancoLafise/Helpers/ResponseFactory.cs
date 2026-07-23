using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.DTOs.Responses;

namespace PruebaTecnicaBancoLafise.Helpers;

public static class ResponseFactory
{
    public static ResponseDto<T> Success<T>(T data, ResponseCode? responseCode = null)
    {
        var code = responseCode ?? ResponseCode.Api200;

        return new ResponseDto<T>
        {
            Code = code.Code,
            Message = code.Message,
            Description = code.Description,
            Timestamp = DateTime.UtcNow,
            Data = data
        };
    }

    public static ResponseDto<object?> Error(ResponseCode responseCode, string? description = null)
    {

        return new ResponseDto<object?>
        {
            Code = responseCode.Code,
            Message = responseCode.Message,
            Description = description ?? responseCode.Description,
            Timestamp = DateTime.UtcNow,
            Data = null
        };
    }
}
