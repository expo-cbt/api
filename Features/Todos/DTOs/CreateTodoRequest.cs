using System.ComponentModel.DataAnnotations;

namespace ExpoCbtApi.Features.Todos.DTOs;

public record CreateTodoRequest(
    [param: Required, StringLength(200, MinimumLength = 3)]
    string Title
);

public record CreateTodoRepositoryRequest(
    [param: Range(1, 11)]
    int UserId,

    [param: Required, StringLength(200, MinimumLength = 3)]
    string Title,

    bool Completed = false

);