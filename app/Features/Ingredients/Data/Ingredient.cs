namespace Cooklog.Features.Ingredients.Data;

using Cooklog.Generators;

[IngredientEntity]
public partial class Ingredient
{
  public int IngredientId { get; set; }
  public string Name { get; set; } = string.Empty;
  public string DefaultUnit { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
