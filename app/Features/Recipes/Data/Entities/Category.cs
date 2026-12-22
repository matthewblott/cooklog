namespace Cooklog.Features.Recipes.Data.Entities;

using Cooklog.Generators;

[Entity]
public partial class Category
{
  public int CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
