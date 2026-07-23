using System.Net;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBancoLafise.DTOs.Requests;
using PruebaTecnicaBancoLafise.DTOs.Responses;
using PruebaTecnicaBancoLafise.Helpers;
using PruebaTecnicaBancoLafise.Services.Interfaces;

namespace PruebaTecnicaBancoLafise.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpPost("deposits")]
    [ProducesResponseType(typeof(ResponseDto<TransactionResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<ResponseDto<TransactionResponse>>> Deposit([FromBody] TransactionRequest request)
    {
        var result = await _transactionService.DepositAsync(request);

        return Ok(ResponseFactory.Success(result));
    }

    [HttpPost("withdrawals")]
    [ProducesResponseType(typeof(ResponseDto<TransactionResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<ResponseDto<TransactionResponse>>> Withdraw([FromBody] TransactionRequest request)
    {
        var result = await _transactionService.WithdrawAsync(request);
        return Ok(ResponseFactory.Success(result));
    }

    [HttpGet("{accountNumber}")]
    [ProducesResponseType(typeof(ResponseDto<TransactionHistoryResponse>), (int)HttpStatusCode.OK)]
    public async Task<ActionResult<ResponseDto<TransactionHistoryResponse>>> GetTransactions(string accountNumber)
    {
        var result = await _transactionService.GetTransactionHistoryAsync(accountNumber);   


        return Ok(ResponseFactory.Success(result)); 
    }
}
