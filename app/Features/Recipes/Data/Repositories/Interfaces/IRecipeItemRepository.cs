namespace Cooklog.Features.Recipes.Data.Repositories.Interfaces;

using Entities;

public interface IRecipeItemRepository : IRepositoryBase<RecipeItem>
{
  IEnumerable<RecipeItem> FindByRecipeId(int recipeId);
  IEnumerable<RecipeItem> FindByIngredientId(int ingredientId);
  void DeleteByRecipeId(int recipeId);
}
