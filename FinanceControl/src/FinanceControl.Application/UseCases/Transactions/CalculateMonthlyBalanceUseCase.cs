using FinanceControl.Application.DTOs;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Interfaces;

namespace FinanceControl.Application.UseCases.Transactions;

public interface ICalculateMonthlyBalanceUseCase
{
    Task<MonthlyBalanceDto> ExecuteAsync(int year, int month);
}

public class CalculateMonthlyBalanceUseCase : ICalculateMonthlyBalanceUseCase
{
    private readonly ITransactionRepository _repository;

    public CalculateMonthlyBalanceUseCase(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<MonthlyBalanceDto> ExecuteAsync(int year, int month)
    {
        var transactions = await _repository.GetByMonthAsync(year, month);

        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var balance = totalIncome - totalExpense;

        return new MonthlyBalanceDto(year, month, totalIncome, totalExpense, balance);
    }
}