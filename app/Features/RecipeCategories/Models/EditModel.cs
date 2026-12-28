namespace Cooklog.Features.RecipeCategories.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.RecipeCategories.Data;

public class EditModel 
{
  public RecipeCategory RecipeCategory { get; set; } = new RecipeCategory();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}
