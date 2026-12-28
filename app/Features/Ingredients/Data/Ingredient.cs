namespace Cooklog.Features.Ingredients.Data;

[RecipeCategoryEntity]
public partial class Ingredient
{
  public int IngredientId { get; set; }
  public string Name { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
