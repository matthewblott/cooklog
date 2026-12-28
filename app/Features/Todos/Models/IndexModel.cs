namespace Cooklog.Features.Todos.Models;

using Features.Todos.Data;

public class IndexModel 
{
  public IEnumerable<Todo> Todos { get; set; } = [];
}
