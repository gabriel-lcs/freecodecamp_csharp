using FinanceControl.Application.DTOs;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Interfaces;


namespace FinanceControl.Application.UseCases.Transactions;

public interface IRegisterExpenseUseCase
{
    Task<TransactionResponseDto> ExecuteAsync(CreateTransactionDto dto);
}

public class RegisterExpenseUseCase : IRegisterExpenseUseCase
{
    private readonly ITransactionRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterExpenseUseCase(
        ITransactionRepository repository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<TransactionResponseDto> ExecuteAsync(CreateTransactionDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new ArgumentException("Category not found");

        var transaction = new Transaction(
            dto.Description,
            dto.Amount,
            dto.Date,
            TransactionType.Expense,
            dto.CategoryId
        );

        await _repository.AddAsync(transaction);
        await _unitOfWork.CommitAsync();

        return new TransactionResponseDto(
            transaction.Id,
            transaction.Description,
            transaction.Amount,
            transaction.Date,
            transaction.Type.ToString(),
            transaction.CategoryId,
            category.Name,
            transaction.CreatedAt
        );
    }
}