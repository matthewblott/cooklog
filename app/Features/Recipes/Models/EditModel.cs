namespace Cooklog.Features.Recipes.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.Recipes.Data.Entities;

public class EditModel 
{
  public Todo Todo { get; set; } = new Todo();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}

