using System.ComponentModel.DataAnnotations;

namespace ExpoCbtApi.Features.Todos.DTOs;

public record CreateTodoRequest(
    [param: Required, StringLength(200, MinimumLength = 3)]
    string Title
);