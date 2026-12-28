namespace Cooklog.Data;

using System.Data;
using Features.Auth.Data;

public interface IAuthDatabase : IDisposable
{
  IUserRepository UserRepository { get; }
  ISessionRepository SessionRepository { get; }  

  void Commit();
}

public class AuthDatabase : IAuthDatabase
{
  private readonly IDbConnection _connection;
  private IDbTransaction _transaction;
  private readonly IUserRepository _userRepository;
  private readonly ISessionRepository _sessionRepository;

  private bool _disposed;

  public AuthDatabase(IDbConnection connection)
  {
    _connection = connection;
    _connection.Open();
    _transaction = _connection.BeginTransaction();
    _userRepository = new UserRepository(_transaction);
    _sessionRepository = new SessionRepository(_transaction);
  }

  public IUserRepository UserRepository => _userRepository;
  public ISessionRepository SessionRepository => _sessionRepository; 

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

  ~AuthDatabase()
  {
    Dispose(false);
  }

}
