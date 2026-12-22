namespace Cooklog.Features.Recipes.Data.Repositories.Implementations;

using System.Data;
using Entities;
using Interfaces;

public class IngredientRepository(IDbTransaction transaction) :
  RepositoryBase<Ingredient>(transaction), IIngredientRepository
{
  public Ingredient? FindByName(string name) =>
    Query(
      $"select {string.Join(",", Ingredient.Columns)} from {Ingredient.TableName} where Name = @name",
      Ingredient.Read,
      cmd => cmd.AddParam("@name", name)).FirstOrDefault();
}
