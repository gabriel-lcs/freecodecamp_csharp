using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.UseCases.Expenses;

public interface IDeleteExpenseUseCase
{
    Task<bool> ExecuteAsync(Guid id);
}

public class DeleteExpenseUseCase : IDeleteExpenseUseCase
{
    private readonly IExpenseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteExpenseUseCase(IExpenseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ExecuteAsync(Guid id)
    {
        var expense = await _repository.GetByIdAsync(id);
        
        if (expense == null) return false;

        await _repository.DeleteAsync(id);
        await _unitOfWork.CommitAsync();

        return true;
    }
}