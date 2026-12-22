namespace Cooklog.Features.Recipes.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class RecipeItemRepository(IDbTransaction transaction) :
  RepositoryBase<RecipeItem>(transaction), IRecipeItemRepository
{
  public IEnumerable<RecipeItem> FindByRecipeId(int recipeId) =>
    Query(
      $"select {string.Join(",", RecipeItem.Columns)} from {RecipeItem.TableName} where RecipeId = @recipeId",
      RecipeItem.Read,
      cmd => cmd.AddParam("@recipeId", recipeId));

  public IEnumerable<RecipeItem> FindByIngredientId(int ingredientId) =>
    Query(
      $"select {string.Join(",", RecipeItem.Columns)} from {RecipeItem.TableName} where IngredientId = @ingredientId",
      RecipeItem.Read,
      cmd => cmd.AddParam("@ingredientId", ingredientId));

  public void DeleteByRecipeId(int recipeId)
  {
    using var cmd = Cmd($"delete from {RecipeItem.TableName} where RecipeId = @recipeId");
    cmd.AddParam("@recipeId", recipeId);
    cmd.ExecuteNonQuery();
  }
}
