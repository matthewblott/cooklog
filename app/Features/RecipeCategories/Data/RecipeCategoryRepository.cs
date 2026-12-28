namespace Cooklog.Features.RecipeCategories.Data;

using System.Data;
using Cooklog.Data;

public interface IRecipeCategoryRepository
{
  IEnumerable<RecipeCategory> All();
  RecipeCategory? Find(int recipeId, int categoryId);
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

public class RecipeCategoryRepository(IDbTransaction transaction) : IRecipeCategoryRepository
{
  private readonly IDbTransaction _transaction = transaction;

  private IDbCommand Cmd(string sql)
  {
    var cmd = _transaction.Connection!.CreateCommand();
    cmd.Transaction = _transaction;
    cmd.CommandText = sql;
    return cmd;
  }

  private IEnumerable<T> Query<T>(string sql, Func<IDataRecord, T> read, Action<IDbCommand>? bind = null)
  {
    using var cmd = Cmd(sql);
    bind?.Invoke(cmd);
    using var r = cmd.ExecuteReader();
    var list = new List<T>();
    while (r.Read())
      list.Add(read(r));
    return list;
  }

  public IEnumerable<RecipeCategory> All() =>
    Query(
      "select RecipeId, CategoryId from RecipeCategories",
      r => new RecipeCategory { RecipeId = r.GetInt32(0), CategoryId = r.GetInt32(1) });

  public RecipeCategory? Find(int recipeId, int categoryId) =>
    Query(
      "select RecipeId, CategoryId from RecipeCategories where RecipeId = @recipeId and CategoryId = @categoryId limit 1",
      r => new RecipeCategory { RecipeId = r.GetInt32(0), CategoryId = r.GetInt32(1) },
      cmd =>
      {
        cmd.AddParam("@recipeId", recipeId);
        cmd.AddParam("@categoryId", categoryId);
      }).FirstOrDefault();

  public void Add(int recipeId, int categoryId)
  {
    using var cmd = Cmd("insert into RecipeCategories (RecipeId, CategoryId) values (@recipeId, @categoryId)");
    cmd.AddParam("@recipeId", recipeId);
    cmd.AddParam("@categoryId", categoryId);
    cmd.ExecuteNonQuery();
  }

  public void Add(RecipeCategory recipeCategory) => Add(recipeCategory.RecipeId, recipeCategory.CategoryId);

  public void Remove(int recipeId, int categoryId)
  {
    using var cmd = Cmd("delete from RecipeCategories where RecipeId = @recipeId and CategoryId = @categoryId");
    cmd.AddParam("@recipeId", recipeId);
    cmd.AddParam("@categoryId", categoryId);
    cmd.ExecuteNonQuery();
  }

  public void Remove(RecipeCategory recipeCategory) => Remove(recipeCategory.RecipeId, recipeCategory.CategoryId);

  public IEnumerable<RecipeCategory> FindByRecipeId(int recipeId) =>
    Query(
      "select RecipeId, CategoryId from RecipeCategories where RecipeId = @recipeId",
      r => new RecipeCategory { RecipeId = r.GetInt32(0), CategoryId = r.GetInt32(1) },
      cmd => cmd.AddParam("@recipeId", recipeId));

  public IEnumerable<RecipeCategory> FindByCategoryId(int categoryId) =>
    Query(
      "select RecipeId, CategoryId from RecipeCategories where CategoryId = @categoryId",
      r => new RecipeCategory { RecipeId = r.GetInt32(0), CategoryId = r.GetInt32(1) },
      cmd => cmd.AddParam("@categoryId", categoryId));

  public IEnumerable<int> GetCategoryIdsByRecipeId(int recipeId) =>
    Query(
      "select CategoryId from RecipeCategories where RecipeId = @recipeId",
      r => r.GetInt32(0),
      cmd => cmd.AddParam("@recipeId", recipeId));

  public IEnumerable<int> GetRecipeIdsByCategoryId(int categoryId) =>
    Query(
      "select RecipeId from RecipeCategories where CategoryId = @categoryId",
      r => r.GetInt32(0),
      cmd => cmd.AddParam("@categoryId", categoryId));

  public bool Exists(int recipeId, int categoryId)
  {
    using var cmd = Cmd("select 1 from RecipeCategories where RecipeId = @recipeId and CategoryId = @categoryId limit 1");
    cmd.AddParam("@recipeId", recipeId);
    cmd.AddParam("@categoryId", categoryId);
    using var r = cmd.ExecuteReader();
    return r.Read();
  }
}
