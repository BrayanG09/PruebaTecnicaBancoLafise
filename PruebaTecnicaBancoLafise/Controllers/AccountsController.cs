using System.Net;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBancoLafise.Catalogs;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Helpers;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseDto<AccountResponse>), (int)HttpStatusCode.Created)]
    public async Task<ActionResult<ResponseDto<AccountResponse>>> CreateAccount([FromBody] CreateAccountRequest request)
    {
        var result = await _accountService.CreateAccountAsync(request);

        return StatusCode((int)ResponseCode.Api201.HttpStatus, ResponseFactory.Success(result, ResponseCode.Api201));
    }

    [HttpGet("{accountNumber}/balance")]
    [ProducesResponseType(typeof(ResponseDto<BalanceResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<ResponseDto<BalanceResponse>>> GetBalance(string accountNumber)
    {
        var result = await _accountService.GetBalanceAsync(accountNumber);  

        return Ok(ResponseFactory.Success(result)); 
    }
}
