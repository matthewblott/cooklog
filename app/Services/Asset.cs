namespace Cooklog.Services;

using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.Extensions.FileProviders;

public static class Asset
{
  private static IFileProvider? _files;
  private static bool _cache;
  private static readonly ConcurrentDictionary<string, string> Cache = new();

  public static void Init(IFileProvider webRoot, bool cache)
  {
    _files = webRoot;
    _cache = cache;
  }

  public static string Url(string path)
  {
    if (_files is null)
      throw new InvalidOperationException("Asset.Init has not been called.");

    return _cache
        ? Cache.GetOrAdd(path, Build)
        : Build(path);
  }

  private static string Build(string path)
  {
    var file = _files!.GetFileInfo(path.TrimStart('/'));

    if (!file.Exists)
      return path;

    using var stream = file.CreateReadStream();
    var hash = Convert.ToHexString(SHA256.HashData(stream))[..12];

    return $"{path}?v={hash}";
  }
}
