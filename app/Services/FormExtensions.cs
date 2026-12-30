namespace Cooklog.Services;

using System;
using System.Globalization;

public static class FormExtensions
{
  public static T Get<T>(this IFormCollection form, string key) where T : struct, IParsable<T> =>
    T.TryParse(form[key], CultureInfo.InvariantCulture, out var value) ? value : default;

  public static string GetString(this IFormCollection form, string key) =>
    form[key].ToString().Trim();
}


