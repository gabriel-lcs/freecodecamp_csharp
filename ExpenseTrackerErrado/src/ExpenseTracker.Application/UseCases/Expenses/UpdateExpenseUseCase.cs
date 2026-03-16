using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.UseCases.Expenses;

public interface IUpdateExpenseUseCase
{
    Task<ExpenseResponseDto?> ExecuteAsync(Guid id, UpdateExpenseDto dto);
}

public class UpdateExpenseUseCase : IUpdateExpenseUseCase
{
    private readonly IExpenseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateExpenseUseCase(IExpenseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ExpenseResponseDto?> ExecuteAsync(Guid id, UpdateExpenseDto dto)
    {
        var expense = await _repository.GetByIdAsync(id);
        
        if (expense == null) return null;

        expense.Update(dto.Description, dto.Amount, dto.Date, dto.Category);
        
        await _repository.UpdateAsync(expense);
        await _unitOfWork.CommitAsync();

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