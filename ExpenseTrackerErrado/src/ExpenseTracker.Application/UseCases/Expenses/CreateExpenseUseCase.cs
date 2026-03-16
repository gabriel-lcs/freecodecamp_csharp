using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.UseCases.Expenses;

public interface ICreateExpenseUseCase
{
    Task<ExpenseResponseDto> ExecuteAsync(CreateExpenseDto dto);
}

public class CreateExpenseUseCase : ICreateExpenseUseCase
{
    private readonly IExpenseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateExpenseUseCase(IExpenseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ExpenseResponseDto> ExecuteAsync(CreateExpenseDto dto)
    {
        var expense = new Expense(dto.Description, dto.Amount, dto.Date, dto.Category);
        
        await _repository.AddAsync(expense);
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