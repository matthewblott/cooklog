namespace Cooklog.Features.RecipeItems.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.RecipeItems.Data;

public class EditModel 
{
  public RecipeItem RecipeItem { get; set; } = new RecipeItem();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}
