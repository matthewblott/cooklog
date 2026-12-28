namespace Cooklog.Features.Ingredients.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.Ingredients.Data;

public class NewModel 
{
  public Ingredient Ingredient { get; set; } = new Ingredient();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}
