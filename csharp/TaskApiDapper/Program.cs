using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// getting database connection from appsettings
string connectionString =
    builder.Configuration.GetConnectionString("TaskDb")
    ?? throw new Exception("Database connection string missing");

// allowing my react app to access this api
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins(
            "http://localhost:5173",
            "http://localhost:5174",
            "http://localhost:5175",
            "http://localhost:5176")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("ReactApp");


// 1. get all tasks, can also filter by completed
app.MapGet("/tasks", async (bool? completed) =>
{
    using var connection = new SqlConnection(connectionString);

    var tasks = await connection.QueryAsync<TaskItem>(
        "dbo.usp_GetTasks",
        new { Completed = completed },
        commandType: CommandType.StoredProcedure);

    return Results.Ok(tasks);
});


// 2. get task using id
app.MapGet("/tasks/{id:int}", async (int id) =>
{
    using var connection = new SqlConnection(connectionString);

    var task = await connection.QueryFirstOrDefaultAsync<TaskItem>(
        "dbo.usp_GetTaskById",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (task == null)
        return Results.NotFound("Task not found");

    return Results.Ok(task);
});


// 3. add a new task
app.MapPost("/tasks", async (CreateTaskRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) ||
        string.IsNullOrWhiteSpace(request.AssignedTo))
    {
        return Results.BadRequest("Enter task and employee name");
    }

    string title = request.Title.Trim();
    string assignedTo = request.AssignedTo.Trim();

    if (title.Length > 200 || assignedTo.Length > 100)
    {
        return Results.BadRequest("Task or employee name is too long");
    }

    using var connection = new SqlConnection(connectionString);

    // stored procedure gives me the new id
    int newId = await connection.QuerySingleAsync<int>(
        "dbo.usp_AddTask",
        new { Title = title, AssignedTo = assignedTo },
        commandType: CommandType.StoredProcedure);

    var task = new TaskItem
    {
        Id = newId,
        Title = title,
        AssignedTo = assignedTo,
        Completed = false
    };

    return Results.Created($"/tasks/{newId}", task);
});


// 4. complete a task
app.MapPatch("/tasks/{id:int}/complete", async (int id) =>
{
    using var connection = new SqlConnection(connectionString);

    // stored procedure returns rows affected
    int rows = await connection.QuerySingleAsync<int>(
        "dbo.usp_CompleteTask",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (rows == 0)
        return Results.NotFound("Task not found");

    return Results.NoContent();
});


// 5. delete a task
app.MapDelete("/tasks/{id:int}", async (int id) =>
{
    using var connection = new SqlConnection(connectionString);

    int rows = await connection.QuerySingleAsync<int>(
        "dbo.usp_DeleteTask",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (rows == 0)
        return Results.NotFound("Task not found");

    return Results.NoContent();
});

app.Run();


// class for task details
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string AssignedTo { get; set; } = "";
    public bool Completed { get; set; }
}


// data received when adding a task
public class CreateTaskRequest
{
    public string Title { get; set; } = "";
    public string AssignedTo { get; set; } = "";
}
