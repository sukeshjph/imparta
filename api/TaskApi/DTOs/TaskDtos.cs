namespace TaskApi.DTOs;

using TaskApi.Models;

public record CreateTaskRequestDto(
    string Title,
    string? Description
);

public record UpdateTaskRequestDto(
    string Title,
    string? Description,
    TaskStatus Status
);

public record UpdateStatusRequestDto(
    TaskStatus Status
);

public record TaskResponseDto(
    Guid Id,
    string Title,
    string? Description,
    TaskStatus Status,
    DateTime CreatedAt
);

public record ProfileImageResponseDto(
    string? ImageUrl
);

public record UploadImageResponseDto(
    string ImageUrl
);
