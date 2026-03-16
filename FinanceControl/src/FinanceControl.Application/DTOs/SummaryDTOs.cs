namespace FinanceControl.Application.DTOs;
public record MonthlyBalanceDto(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Balance
);

public record MonthlyTransactionsDto(
    int Year,
    int Month,
    IEnumerable<TransactionResponseDto> Transactions,
    MonthlyBalanceDto Summary
);