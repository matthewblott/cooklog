namespace Cooklog.Features.Categories.Data;

using System.Data;
using Cooklog.Data;

public interface ICategoryRepository : IRepositoryBase<Category>
{
  Category? FindByName(string categoryName);
  IEnumerable<Category> FindByRecipeId(int recipeId);
}

public class CategoryRepository(IDbTransaction transaction) :
  RepositoryBase<Category>(transaction), ICategoryRepository
{
  public Category? FindByName(string categoryName) =>
    Query(
      $"select {string.Join(",", Category.Columns)} from {Category.TableName} where CategoryName = @categoryName",
      Category.Read,
      cmd => cmd.AddParam("@categoryName", categoryName)).FirstOrDefault();

  public IEnumerable<Category> FindByRecipeId(int recipeId) =>
    Query(
      $"select c.{string.Join(",c.", Category.Columns)} from {Category.TableName} c " +
      $"inner join RecipeCategories rc on c.CategoryId = rc.CategoryId " +
      $"where rc.RecipeId = @recipeId",
      Category.Read,
      cmd => cmd.AddParam("@recipeId", recipeId));
}
