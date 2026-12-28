namespace Cooklog.Features.Categories.Models;

using Features.Categories.Data;

public class IndexModel 
{
  public IEnumerable<Category> Categories { get; set; } = [];
}
