namespace Cooklog.Features.Ingredients.Data;

using System.Data;
using Cooklog.Data;

public interface IIngredientRepository : IRepositoryBase<Ingredient>
{
  IEnumerable<Ingredient> FindByName(string name);
}

public class IngredientRepository(IDbTransaction transaction) :
  RepositoryBase<Ingredient>(transaction), IIngredientRepository
{
  public IEnumerable<Ingredient> FindByName(string name) =>
    Query(
      $"select {string.Join(",", Ingredient.Columns)} from {Ingredient.TableName} where Name Like @name",
      Ingredient.Read,
      cmd => cmd.AddParam("@name", $"%{name}%"));
}
