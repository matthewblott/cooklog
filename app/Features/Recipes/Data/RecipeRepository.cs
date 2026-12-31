namespace Cooklog.Features.Recipes.Data;

using System.Data;
using Cooklog.Data;

public interface IRecipeRepository : IRepositoryBase<Recipe>
{
  IEnumerable<Recipe> FindByName(string recipeName);
  IEnumerable<Recipe> FindByCategoryId(int categoryId);
}

public class RecipeRepository(IDbTransaction transaction) :
  RepositoryBase<Recipe>(transaction), IRecipeRepository
{
  public IEnumerable<Recipe> FindByName(string recipeName) =>
    Query(
      $"select {string.Join(",", Recipe.Columns)} from {Recipe.TableName} where RecipeName like @recipeName",
      Recipe.Read,
      cmd => cmd.AddParam("@recipeName", $"%{recipeName}%"));

  public IEnumerable<Recipe> FindByCategoryId(int categoryId) =>
    Query(
      $"select r.{string.Join(",r.", Recipe.Columns)} from {Recipe.TableName} r " +
      $"inner join RecipeCategories rc on r.RecipeId = rc.RecipeId " +
      $"where rc.CategoryId = @categoryId",
      Recipe.Read,
      cmd => cmd.AddParam("@categoryId", categoryId));
}
