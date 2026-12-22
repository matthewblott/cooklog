namespace Cooklog.Services;

public static class RequestExtensions
{
  private const string IosAgent = "Hotwire Native iOS";
  private const string AndroidAgent = "Hotwire Native Android";

  public static bool IsIosApp(this HttpRequest request) =>
    request.UserAgent().Contains(IosAgent, StringComparison.Ordinal);

  public static bool IsAndroidApp(this HttpRequest request) =>
    request.UserAgent().Contains(AndroidAgent, StringComparison.Ordinal);

  public static bool IsNativeApp(this HttpRequest request) =>
    request.IsIosApp() || request.IsAndroidApp();

  private static string UserAgent(this HttpRequest request) =>
    request.Headers.UserAgent.ToString();
}
