
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

// connecting to my sql server
string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LearningJourneyTasks;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

try
{
    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("Connected to SQL Server using Dapper");

    // simple menu for testing
    while (true)
    {
        Console.WriteLine("\n--- Dapper Task Manager ---");
        Console.WriteLine("1. View all tasks");
        Console.WriteLine("2. Get task by id");
        Console.WriteLine("3. Add task");
        Console.WriteLine("4. Complete task");
        Console.WriteLine("5. Delete task");
        Console.WriteLine("0. Exit");

        Console.Write("Choose option: ");
        string choice = Console.ReadLine()?.Trim() ?? "";

        if (choice == "0")
        {
            Console.WriteLine("Exiting...");
            break;
        }
        else if (choice == "1")
        {
            await ViewTasks(connection);
        }
        else if (choice == "2")
        {
            await GetTaskById(connection);
        }
        else if (choice == "3")
        {
            await AddTask(connection);
        }
        else if (choice == "4")
        {
            await CompleteTask(connection);
        }
        else if (choice == "5")
        {
            await DeleteTask(connection);
        }
        else
        {
            Console.WriteLine("Invalid option");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}


// 1. get all tasks
static async Task ViewTasks(SqlConnection connection)
{
    var tasks = await connection.QueryAsync<TaskItem>(
        "dbo.usp_GetTasks",
        commandType: CommandType.StoredProcedure);

    Console.WriteLine("\nAll tasks:");

    bool found = false;

    foreach (var task in tasks)
    {
        found = true;
        Console.WriteLine(
            $"{task.Id} - {task.Title} - {task.AssignedTo} - Completed: {task.Completed}");
    }

    if (!found)
        Console.WriteLine("No tasks found");
}


// 2. get task using id
static async Task GetTaskById(SqlConnection connection)
{
    Console.Write("Enter task id: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Enter a valid id");
        return;
    }

    var task = await connection.QueryFirstOrDefaultAsync<TaskItem>(
        "dbo.usp_GetTaskById",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (task == null)
    {
        Console.WriteLine("Task not found");
    }
    else
    {
        Console.WriteLine(
            $"{task.Id} - {task.Title} - {task.AssignedTo} - Completed: {task.Completed}");
    }
}


// 3. add task
static async Task AddTask(SqlConnection connection)
{
    Console.Write("Enter task title: ");
    string title = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Enter employee name: ");
    string assignedTo = Console.ReadLine()?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(title) ||
        string.IsNullOrWhiteSpace(assignedTo))
    {
        Console.WriteLine("Both fields are required");
        return;
    }

    if (title.Length > 200 || assignedTo.Length > 100)
    {
        Console.WriteLine("Title or employee name is too long");
        return;
    }

    // getting new id from stored procedure
    int newId = await connection.QuerySingleAsync<int>(
        "dbo.usp_AddTask",
        new { Title = title, AssignedTo = assignedTo },
        commandType: CommandType.StoredProcedure);

    Console.WriteLine($"Task added. New ID: {newId}");
}


// 4. complete a task
static async Task CompleteTask(SqlConnection connection)
{
    Console.Write("Enter task id to complete: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Enter a valid id");
        return;
    }

    // getting rows affected from procedure
    int rows = await connection.QuerySingleAsync<int>(
        "dbo.usp_CompleteTask",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (rows > 0)
        Console.WriteLine("Task marked as completed");
    else
        Console.WriteLine("Task not found");
}


// 5. delete task
static async Task DeleteTask(SqlConnection connection)
{
    Console.Write("Enter task id to delete: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Enter a valid id");
        return;
    }

    // checking which task im deleting
    var task = await connection.QueryFirstOrDefaultAsync<TaskItem>(
        "dbo.usp_GetTaskById",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (task == null)
    {
        Console.WriteLine("Task not found");
        return;
    }

    Console.WriteLine($"Task to delete: {task.Title}");

    Console.Write("Type DELETE to confirm: ");
    string confirm = Console.ReadLine()?.Trim() ?? "";

    if (confirm != "DELETE")
    {
        Console.WriteLine("Delete cancelled");
        return;
    }

    int rows = await connection.QuerySingleAsync<int>(
        "dbo.usp_DeleteTask",
        new { Id = id },
        commandType: CommandType.StoredProcedure);

    if (rows > 0)
        Console.WriteLine("Task deleted successfully");
    else
        Console.WriteLine("Task not found");
}


// class for task data
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string AssignedTo { get; set; } = "";
    public bool Completed { get; set; }
}
