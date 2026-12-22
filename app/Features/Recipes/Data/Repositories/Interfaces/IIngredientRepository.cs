namespace Cooklog.Features.Recipes.Data.Repositories.Interfaces;

using Entities;

public interface IIngredientRepository : IRepositoryBase<Ingredient>
{
  Ingredient? FindByName(string name);
}
