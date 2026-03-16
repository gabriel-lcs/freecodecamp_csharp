using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.UseCases.Expenses;

public interface IGetAllExpensesUseCase
{
    Task<IEnumerable<ExpenseResponseDto>> ExecuteAsync();
}

public class GetAllExpensesUseCase : IGetAllExpensesUseCase
{
    private readonly IExpenseRepository _repository;

    public GetAllExpensesUseCase(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ExpenseResponseDto>> ExecuteAsync()
    {
        var expenses = await _repository.GetAllAsync();
        
        return expenses.Select(e => new ExpenseResponseDto(
            e.Id,
            e.Description,
            e.Amount,
            e.Date,
            e.Category,
            e.CreatedAt
        ));
    }
}