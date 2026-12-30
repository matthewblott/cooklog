namespace Cooklog.Features.Shared.Models;

public sealed record HeaderModel(string Title, Func<Task> RenderControls);
