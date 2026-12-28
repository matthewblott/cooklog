namespace Cooklog.Features.Todos.Data;

using System.Data;
using Cooklog.Data;

public interface ITodoRepository : IRepositoryBase<Todo>
{
  
}

public class TodoRepository(IDbTransaction transaction) :
  RepositoryBase<Todo>(transaction), ITodoRepository
{
  
}
