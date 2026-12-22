namespace Cooklog.Features.Recipes.Data.Repositories.Interfaces;

using Entities;

public interface IRecipeRepository : IRepositoryBase<Recipe>
{
  Recipe? FindByName(string recipeName);
  IEnumerable<Recipe> FindByCategoryId(int categoryId);
}
