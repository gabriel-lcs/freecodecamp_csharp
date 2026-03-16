using FinanceControl.Application.DTOs;
using FinanceControl.Application.UseCases.Transactions;
using Microsoft.AspNetCore.Mvc;

namespace FinanceControl.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly IRegisterExpenseUseCase _registerExpense;
    private readonly IRegisterIncomeUseCase _registerIncome;
    private readonly IGetMonthlyTransactionsUseCase _getMonthlyTransactions;
    private readonly ICalculateMonthlyBalanceUseCase _calculateBalance;

    public TransactionsController(
        IRegisterExpenseUseCase registerExpense,
        IRegisterIncomeUseCase registerIncome,
        IGetMonthlyTransactionsUseCase getMonthlyTransactions,
        ICalculateMonthlyBalanceUseCase calculateBalance)
    {
        _registerExpense = registerExpense;
        _registerIncome = registerIncome;
        _getMonthlyTransactions = getMonthlyTransactions;
        _calculateBalance = calculateBalance;
    }

    [HttpPost("expense")]
    public async Task<ActionResult<TransactionResponseDto>> RegisterExpense(
        [FromBody] CreateTransactionDto dto)
    {
        try
        {
            var result = await _registerExpense.ExecuteAsync(dto);
            return CreatedAtAction(nameof(RegisterExpense), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("income")]
    public async Task<ActionResult<TransactionResponseDto>> RegisterIncome(
        [FromBody] CreateTransactionDto dto)
    {
        try
        {
            var result = await _registerIncome.ExecuteAsync(dto);
            return CreatedAtAction(nameof(RegisterIncome), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("monthly/{year}/{month}")]
    public async Task<ActionResult<MonthlyTransactionsDto>> GetMonthlyTransactions(
        int year, int month)
    {
        if (month < 1 || month > 12)
            return BadRequest(new { error = "Invalid month" });

        var result = await _getMonthlyTransactions.ExecuteAsync(year, month);
        return Ok(result);
    }

    [HttpGet("balance/{year}/{month}")]
    public async Task<ActionResult<MonthlyBalanceDto>> GetMonthlyBalance(
        int year, int month)
    {
        if (month < 1 || month > 12)
            return BadRequest(new { error = "Invalid month" });

        var result = await _calculateBalance.ExecuteAsync(year, month);
        return Ok(result);
    }
}