namespace Cooklog.Features.Recipes.Data.Entities;

using Cooklog.Generators;

[Entity]
public partial class Ingredient
{
  public int IngredientId { get; set; }
  public string Name { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
