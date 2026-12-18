using System.ComponentModel.DataAnnotations;

namespace ExpoCbtApi.Features.Todos.DTOs;

public record CreateTodoRequest(
    [param: Required, StringLength(160, MinimumLength = 3)]
    string Title
);

public record CreateTodoPayload(
    int UserId,
    string Title,
    bool Completed = false
);