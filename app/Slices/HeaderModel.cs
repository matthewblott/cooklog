namespace Cooklog.Slices;

public sealed record HeaderModel(string Title, Func<Task> RenderControls);
