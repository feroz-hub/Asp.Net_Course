// TodoMinimalApi — kata #1 (Minimal API)
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var todos = new List<Todo>();

app.MapGet("/todos", () => todos);
app.MapPost("/todos", (Todo t) => { todos.Add(t); return Results.Created($"/todos/{t.Id}", t); });
app.MapDelete("/todos/{id:guid}", (Guid id) =>
{
    todos.RemoveAll(x => x.Id == id);
    return Results.NoContent();
});

app.Run();

/// <summary>Tiny todo record.</summary>
public record Todo(Guid Id, string Title, bool Done);
