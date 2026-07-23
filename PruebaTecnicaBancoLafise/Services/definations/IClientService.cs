using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;

namespace PruebaTecnicaBancoLafise.Services.Interfaces;

public interface IClientService
{
    Task<ClientResponse> CreateClientAsync(CreateClientRequest request);
    Task<IReadOnlyList<ClientResponse>> GetClientsAsync();
}
