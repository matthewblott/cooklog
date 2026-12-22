namespace Cooklog.Features.Recipes.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class RecipeRepository(IDbTransaction transaction) :
  RepositoryBase<Recipe>(transaction), IRecipeRepository
{
  public Recipe? FindByName(string recipeName) =>
    Query(
      $"select {string.Join(",", Recipe.Columns)} from {Recipe.TableName} where RecipeName = @recipeName",
      Recipe.Read,
      cmd => cmd.AddParam("@recipeName", recipeName)).FirstOrDefault();

  public IEnumerable<Recipe> FindByCategoryId(int categoryId) =>
    Query(
      $"select r.{string.Join(",r.", Recipe.Columns)} from {Recipe.TableName} r " +
      $"inner join RecipeCategories rc on r.RecipeId = rc.RecipeId " +
      $"where rc.CategoryId = @categoryId",
      Recipe.Read,
      cmd => cmd.AddParam("@categoryId", categoryId));
}
