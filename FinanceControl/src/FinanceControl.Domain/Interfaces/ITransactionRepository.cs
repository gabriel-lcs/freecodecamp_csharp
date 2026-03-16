using FinanceControl.Domain.Entities;

namespace FinanceControl.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id);
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<IEnumerable<Transaction>> GetByMonthAsync(int year, int month);
    Task<Transaction> AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(Guid id);
    Task<decimal> GetMonthlyBalanceAsync(int year, int month);
}