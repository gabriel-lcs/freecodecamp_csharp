namespace ExpenseTracker.Application.DTOs;

public record CreateExpenseDto(
    string Description,
    decimal Amount,
    DateTime Date,
    string Category
);