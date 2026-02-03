
 using Dapper;
   using Microsoft.Data.Sqlite;
//connection
var builder = WebApplication.CreateBuilder(args);
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "data", "app.db");
var connectionString = $"Data Source={dbPath}";
// automacic db creation
if(!File.Exists(dbPath)!);// create folder if not exists
{
    var dir = Path.GetDirectoryName(dbPath) ?? ".";
    Directory.CreateDirectory(dir);
   Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
   using var connection = new SqliteConnection(connectionString);
   //connection.Open();
   connection.Execute(@"
      CREATE TABLE IF NOT EXIST Todos (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Text TEXT NOT NULL

      );
   ");
}
app.MapGet("/todos", async () =>
{
    using var connection = new SqliteConnection(connectionString);
    var todos = await connection.QueryAsync<Todo>(
            "SELECT Id, Text FROM Todos");
    return todos;
});

app.MapPost("/todos", async (Todo todo) =>
{
    using var connection = new SqliteConnection(connectionString);
    var id = await connection.ExecuteAsync(
        "INSERT INTO Todos (Text) VALUES (@Text)",
        new { todo.Text });
    return Results.Created($"/todos/", todo);
});

app.Run();
 record Todo(int Id, string Text);