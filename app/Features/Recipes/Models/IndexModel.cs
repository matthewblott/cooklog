namespace Cooklog.Features.Recipes.Models;

using Features.Recipes.Data;

public class IndexModel 
{
  public IEnumerable<Recipe> Recipes { get; set; } = [];
}
