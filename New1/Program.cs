using Dapper;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connectionString = "Data Source=todos.db";

// Sørg for at tabellen finnes
using (var connection = new SqliteConnection(connectionString))
{
    connection.Execute(
        @"CREATE TABLE IF NOT EXISTS Todos (
            Id   INTEGER PRIMARY KEY AUTOINCREMENT,
            Text TEXT NOT NULL
        )"
    );
}

app.MapGet("/todos", async () =>
{
    using var connection = new SqliteConnection(connectionString);
    var todos = await connection.QueryAsync<Todo>(
        "SELECT Id, Text FROM Todos"
    );
    return todos;
});

app.MapPost("/todos", async (Todo todo) =>
{
    using var connection = new SqliteConnection(connectionString);
    await connection.ExecuteAsync(
        "INSERT INTO Todos (Text) VALUES (@Text)",
        todo
    );
    return Results.Created("/todos", todo);
});

app.Run();