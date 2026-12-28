namespace Cooklog.Features.Recipes.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.Recipes.Data;

public class EditModel 
{
  public Recipe Recipe { get; set; } = new Recipe();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}
