using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.UseCases.Expenses;

public interface IGetExpenseByIdUseCase
{
    Task<ExpenseResponseDto?> ExecuteAsync(Guid id);
}

public class GetExpenseByIdUseCase : IGetExpenseByIdUseCase
{
    private readonly IExpenseRepository _repository;

    public GetExpenseByIdUseCase(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<ExpenseResponseDto?> ExecuteAsync(Guid id)
    {
        var expense = await _repository.GetByIdAsync(id);
        
        if (expense == null) return null;

        return new ExpenseResponseDto(
            expense.Id,
            expense.Description,
            expense.Amount,
            expense.Date,
            expense.Category,
            expense.CreatedAt
        );
    }
}