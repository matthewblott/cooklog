namespace Todos.Slices;

using Microsoft.AspNetCore.Html;

public sealed record HeaderModel(string Title, HtmlString Controls);
