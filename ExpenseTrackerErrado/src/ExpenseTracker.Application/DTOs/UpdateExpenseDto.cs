namespace ExpenseTracker.Application.DTOs;

public record UpdateExpenseDto(
    string Description,
    decimal Amount,
    DateTime Date,
    string Category
);