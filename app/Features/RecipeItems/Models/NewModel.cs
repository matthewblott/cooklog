namespace Cooklog.Features.RecipeItems.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.RecipeItems.Data;

public class NewModel 
{
  public RecipeItem RecipeItem { get; set; } = new RecipeItem();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
  public string IngredientName { get; set; } = string.Empty;
}
