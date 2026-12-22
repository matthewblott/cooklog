namespace Cooklog.Features.Recipes.Data;

using Features.Recipes.Data.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
  IIngredientRepository IngredientRepository { get; }
  IRecipeRepository RecipeRepository { get; }
  IRecipeItemRepository RecipeItemRepository { get; }
  ICategoryRepository CategoryRepository { get; }
  IRecipeCategoryRepository RecipeCategoryRepository { get; }
  ITodoRepository TodoRepository { get; }
  
  void Commit();
}
