namespace Cooklog.Features.Recipes.Models;

using Features.Recipes.Data.Entities;

public class IndexModel 
{
  public IEnumerable<Todo> Todos { get; set; } = [];
}
