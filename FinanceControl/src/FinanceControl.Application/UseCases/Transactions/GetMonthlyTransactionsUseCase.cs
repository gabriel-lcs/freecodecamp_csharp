using FinanceControl.Application.DTOs;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Interfaces;

namespace FinanceControl.Application.UseCases.Transactions;

public interface IGetMonthlyTransactionsUseCase
{
    Task<MonthlyTransactionsDto> ExecuteAsync(int year, int month);
}

public class GetMonthlyTransactionsUseCase : IGetMonthlyTransactionsUseCase
{
    private readonly ITransactionRepository _repository;

    public GetMonthlyTransactionsUseCase(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<MonthlyTransactionsDto> ExecuteAsync(int year, int month)
    {
        var transactions = await _repository.GetByMonthAsync(year, month);
        
        var transactionDtos = transactions.Select(t => new TransactionResponseDto(
            t.Id,
            t.Description,
            t.Amount,
            t.Date,
            t.Type.ToString(),
            t.CategoryId,
            t.Category?.Name ?? "Unknown",
            t.CreatedAt
        )).ToList();

        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var balance = totalIncome - totalExpense;

        var summary = new MonthlyBalanceDto(year, month, totalIncome, totalExpense, balance);

        return new MonthlyTransactionsDto(year, month, transactionDtos, summary);
    }
}