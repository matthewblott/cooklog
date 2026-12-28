namespace Cooklog.Features.Auth.Data;

using System.Data;
using Cooklog.Data;

public interface IUserRepository : IRepositoryBase<User>
{
  IEnumerable<User> FindByEmail(string email);
}

public class UserRepository(IDbTransaction transaction) :
  RepositoryBase<User>(transaction), IUserRepository
{
  public IEnumerable<User> FindByEmail(string email) =>
    Query(
      $"select {string.Join(",", User.Columns)} from {User.TableName} where Email = @email",
      User.Read,
      cmd => cmd.AddParam("@email", email));
}
