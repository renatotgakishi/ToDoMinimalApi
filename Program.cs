using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// String de conexão
var connectionString = "Server=localhost;Database=ToDoDb;Trusted_Connection=True;TrustServerCertificate=True;";
//var connectionString = "Server=localhost;Database=ToDoDb;User Id=ToDoUser;Password=SuaSenhaForte123!;";

// Registrar o DbContext
builder.Services.AddDbContext<ToDoDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Criar o banco e as tabelas automaticamente
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ToDoDbContext>();
    db.Database.EnsureCreated();
}

// Endpoints da Minimal API
app.MapGet("/todos", async (ToDoDbContext db) =>
    await db.ToDoItems.ToListAsync());

app.MapGet("/todos/{id}", async (int id, ToDoDbContext db) =>
    await db.ToDoItems.FindAsync(id) is ToDoItem todo
        ? Results.Ok(todo)
        : Results.NotFound());

app.MapPost("/todos", async (ToDoItem todo, ToDoDbContext db) =>
{
    db.ToDoItems.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", async (int id, ToDoItem input, ToDoDbContext db) =>
{
    var todo = await db.ToDoItems.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.Title = input.Title;
    todo.IsDone = input.IsDone;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/todos/{id}", async (int id, ToDoDbContext db) =>
{
    var todo = await db.ToDoItems.FindAsync(id);
    if (todo is null) return Results.NotFound();

    db.ToDoItems.Remove(todo);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

public class ToDoDbContext : DbContext
{
    public ToDoDbContext(DbContextOptions<ToDoDbContext> options)
        : base(options) { }

    public DbSet<ToDoItem> ToDoItems => Set<ToDoItem>();
}

public class ToDoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}