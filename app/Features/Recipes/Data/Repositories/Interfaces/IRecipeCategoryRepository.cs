namespace Cooklog.Features.Recipes.Data.Repositories.Interfaces;

using Entities;

public interface IRecipeCategoryRepository
{
  void Add(int recipeId, int categoryId);
  void Add(RecipeCategory recipeCategory);
  void Remove(int recipeId, int categoryId);
  void Remove(RecipeCategory recipeCategory);
  IEnumerable<RecipeCategory> FindByRecipeId(int recipeId);
  IEnumerable<RecipeCategory> FindByCategoryId(int categoryId);
  IEnumerable<int> GetCategoryIdsByRecipeId(int recipeId);
  IEnumerable<int> GetRecipeIdsByCategoryId(int categoryId);
  bool Exists(int recipeId, int categoryId);
}
