namespace Cooklog.Features.Recipes.Data.Entities;

using Cooklog.Generators;

[Entity]
public partial class RecipeItem
{
  public int RecipeItemId { get; set; }
  public int RecipeId { get; set; }
  public int IngredientId { get; set; }
  public double? Quantity { get; set; }
  public string? Unit { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
