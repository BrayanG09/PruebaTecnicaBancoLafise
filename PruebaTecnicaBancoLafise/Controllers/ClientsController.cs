using System.Net;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Helpers;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseDto<IReadOnlyList<ClientResponse>>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<ResponseDto<IReadOnlyList<ClientResponse>>>> GetClients()
    {
        var result = await _clientService.GetClientsAsync();
        return Ok(ResponseFactory.Success(result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseDto<ClientResponse>), (int)HttpStatusCode.Created)]
    public async Task<ActionResult<ResponseDto<ClientResponse>>> CreateClient([FromBody] CreateClientRequest request)
    {
        var result = await _clientService.CreateClientAsync(request);       
        return StatusCode((int)ResponseCode.Api201.HttpStatus, ResponseFactory.Success(result, ResponseCode.Api201));
    }
}
