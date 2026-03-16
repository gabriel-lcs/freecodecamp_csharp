namespace ExpenseTracker.Application.DTOs;

public record ExpenseResponseDto(
    Guid Id,
    string Description,
    decimal Amount,
    DateTime Date,
    string Category,
    DateTime CreatedAt
);