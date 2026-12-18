namespace Todos.Slices;

public sealed record HeaderModel(string Title, Func<Task> RenderControls);
