namespace Cooklog.Features.RecipeCategories.Models;

using Features.RecipeCategories.Data;

public class IndexModel 
{
  public IEnumerable<RecipeCategory> RecipeCategories { get; set; } = [];
}
