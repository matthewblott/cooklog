namespace Cooklog.Services;

public sealed class NativeApp(IHttpContextAccessor accessor)
{
  private HttpRequest? Request => accessor.HttpContext?.Request;

  public bool IsIos => Request?.IsIosApp() ?? false;
  public bool IsAndroid => Request?.IsAndroidApp() ?? false;
  public bool IsNative => IsIos || IsAndroid;
}
