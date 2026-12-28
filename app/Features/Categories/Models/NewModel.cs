namespace Cooklog.Features.Categories.Models;

using Microsoft.AspNetCore.Antiforgery;
using Features.Categories.Data;

public class NewModel 
{
  public Category Category { get; set; } = new Category();
  public AntiforgeryTokenSet Tokens { get; set; } = default!;
}
