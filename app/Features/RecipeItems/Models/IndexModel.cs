namespace Cooklog.Features.RecipeItems.Models;

using Features.RecipeItems.Data;

public class IndexModel 
{
  public IEnumerable<RecipeItem> RecipeItems { get; set; } = [];
}
