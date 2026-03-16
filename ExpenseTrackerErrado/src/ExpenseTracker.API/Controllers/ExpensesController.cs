using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.UseCases.Expenses;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly ICreateExpenseUseCase _createExpense;
    private readonly IGetAllExpensesUseCase _getAllExpenses;
    private readonly IGetExpenseByIdUseCase _getExpenseById;
    private readonly IUpdateExpenseUseCase _updateExpense;
    private readonly IDeleteExpenseUseCase _deleteExpense;

    public ExpensesController(
        ICreateExpenseUseCase createExpense,
        IGetAllExpensesUseCase getAllExpenses,
        IGetExpenseByIdUseCase getExpenseById,
        IUpdateExpenseUseCase updateExpense,
        IDeleteExpenseUseCase deleteExpense)
    {
        _createExpense = createExpense;
        _getAllExpenses = getAllExpenses;
        _getExpenseById = getExpenseById;
        _updateExpense = updateExpense;
        _deleteExpense = deleteExpense;
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponseDto>> Create([FromBody] CreateExpenseDto dto)
    {
        try
        {
            var result = await _createExpense.ExecuteAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetAll()
    {
        var result = await _getAllExpenses.ExecuteAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ExpenseResponseDto>> GetById(Guid id)
    {
        var result = await _getExpenseById.ExecuteAsync(id);
        
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ExpenseResponseDto>> Update(Guid id, [FromBody] UpdateExpenseDto dto)
    {
        try
        {
            var result = await _updateExpense.ExecuteAsync(id, dto);
            
            if (result == null)
                return NotFound();

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var result = await _deleteExpense.ExecuteAsync(id);
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}