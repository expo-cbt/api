namespace ExpoCbtApi.Features.Todos.DTOs;

public record TodoResponse(
    int Id,
    string Title,
    bool IsCompleted,
    int UserId
);