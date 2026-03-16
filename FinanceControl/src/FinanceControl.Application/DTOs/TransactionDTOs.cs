namespace FinanceControl.Application.DTOs;

public record CreateTransactionDto(
    string Description,
    decimal Amount,
    DateTime Date,
    int Type,
    Guid CategoryId
);

public record UpdateTransactionDto(
    string Description,
    decimal Amount,
    DateTime Date,
    Guid CategoryId
);

public record TransactionResponseDto(
    Guid Id,
    string Description,
    decimal Amount,
    DateTime Date,
    string Type,
    Guid CategoryId,
    string CategoryName,
    DateTime CreatedAt
);