namespace Cooklog.Features.Ingredients.Models;

using Features.Ingredients.Data;

public class IndexModel 
{
  public IEnumerable<Ingredient> Ingredients { get; set; } = [];
}
