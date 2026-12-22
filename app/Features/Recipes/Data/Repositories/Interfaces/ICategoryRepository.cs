namespace Cooklog.Features.Recipes.Data.Repositories.Interfaces;

using Entities;

public interface ICategoryRepository : IRepositoryBase<Category>
{
  Category? FindByName(string categoryName);
  IEnumerable<Category> FindByRecipeId(int recipeId);
}
