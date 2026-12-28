namespace Cooklog.Features.Categories.Data;

using Cooklog.Generators;

[CategoryEntity]
public partial class Category
{
  public int CategoryId { get; set; }
  public string CategoryName { get; set; } = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.Now;
  public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
