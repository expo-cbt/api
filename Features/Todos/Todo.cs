namespace ExpoCbtApi.Features.Todos;

//   {
//     "userId": 1,
//     "id": 1,
//     "title": "delectus aut autem",
//     "completed": false
//   }
public class Todo
{
    public int UserId { get; set; }
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool Completed { get; set; } 
}
