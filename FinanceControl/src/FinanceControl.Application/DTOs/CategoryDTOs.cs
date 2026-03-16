namespace FinanceControl.Application.DTOs;

public record CreateCategoryDto(
    string Name,
    string Description,
    string Color
);

public record UpdateCategoryDto(
    string Name,
    string Description,
    string Color
);

public record CategoryResponseDto(
    Guid Id,
    string Name,
    string Description,
    string Color,
    DateTime CreatedAt
);