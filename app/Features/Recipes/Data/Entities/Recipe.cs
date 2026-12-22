namespace Cooklog.Features.Recipes.Data.Entities;

using Cooklog.Generators;

[Entity]
public partial class Recipe
{
  public int RecipeId { get; set; }
  public string RecipeName { get; set; } = string.Empty;
  public int? Servings { get; set; }
  public string Method { get; set; } = string.Empty;
  public string? Notes { get; set; }
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
