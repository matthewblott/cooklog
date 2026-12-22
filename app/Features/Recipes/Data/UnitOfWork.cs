namespace Cooklog.Features.Recipes.Data;

using System.Data;
using Features.Recipes.Data.Repositories.Implementations;
using Features.Recipes.Data.Repositories.Interfaces;

public class UnitOfWork : IUnitOfWork
{
  private readonly IDbConnection _connection;
  private IDbTransaction _transaction;
  private readonly IIngredientRepository _ingredientRepository;
  private readonly IRecipeRepository _recipeRepository;
  private readonly IRecipeItemRepository _recipeItemRepository;
  private readonly ICategoryRepository _categoryRepository;
  private readonly IRecipeCategoryRepository _recipeCategoryRepository;
  private readonly ITodoRepository _todoRepository;
  
  private bool _disposed;

  public UnitOfWork(IDbConnection connection)
  {
    _connection = connection;
    _connection.Open();
    _transaction = _connection.BeginTransaction();
    _ingredientRepository = new IngredientRepository(_transaction);
    _recipeRepository = new RecipeRepository(_transaction);
    _recipeItemRepository = new RecipeItemRepository(_transaction);
    _categoryRepository = new CategoryRepository(_transaction);
    _recipeCategoryRepository = new RecipeCategoryRepository(_transaction);
    _todoRepository = new TodoRepository(_transaction);
  }

  public IIngredientRepository IngredientRepository => _ingredientRepository;
  public IRecipeRepository RecipeRepository => _recipeRepository;
  public IRecipeItemRepository RecipeItemRepository => _recipeItemRepository;
  public ICategoryRepository CategoryRepository => _categoryRepository;
  public IRecipeCategoryRepository RecipeCategoryRepository => _recipeCategoryRepository;
  public ITodoRepository TodoRepository => _todoRepository;
  
  public void Commit()
  {
    ObjectDisposedException.ThrowIf(_disposed, this);

    try
    {
      _transaction.Commit();
    }
    catch
    {
      _transaction.Rollback();
      throw;
    }
    finally
    {
      _transaction.Dispose();
      _transaction = _connection.BeginTransaction();
    }
  }

  public void Dispose()
  {
    Dispose(true);
    GC.SuppressFinalize(this);
  }

  private void Dispose(bool disposing)
  {
    if (_disposed)
    {
      return;
    }
  
    _disposed = true;
    
    if(!disposing)
    {
      return;
    }

    _transaction.Dispose();
    _connection.Dispose();
  }

  ~UnitOfWork()
  {
    Dispose(false);
  }

}
