using System.Data;
using Microsoft.Data.SqlClient;

// connecting to my sql database
string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=LearningJourneyTasks;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();

    Console.WriteLine("Connected to SQL Server");

    // simple menu to test my stored procedures
    while (true)
    {
        Console.WriteLine("\n--- Task Manager ---");
        Console.WriteLine("1. View all tasks");
        Console.WriteLine("2. Get task by id");
        Console.WriteLine("3. Add task");
        Console.WriteLine("4. Complete task");
        Console.WriteLine("5. Delete task");
        Console.WriteLine("0. Exit");

        Console.Write("Choose an option: ");
        string choice = Console.ReadLine()?.Trim() ?? "";

        if (choice == "0")
        {
            Console.WriteLine("Exiting...");
            break;
        }
        else if (choice == "1")
        {
            GetAllTasks(connection);
        }
        else if (choice == "2")
        {
            Console.Write("Enter task id: ");

            if (int.TryParse(Console.ReadLine(), out int id))
                GetTaskById(connection, id);
            else
                Console.WriteLine("Enter a valid id");
        }
        else if (choice == "3")
        {
            AddTask(connection);
        }
        else if (choice == "4")
        {
            CompleteTask(connection);
        }
        else if (choice == "5")
        {
            DeleteTask(connection);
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


// getting all tasks
static void GetAllTasks(SqlConnection connection)
{
    using var command = new SqlCommand("dbo.usp_GetTasks", connection);
    command.CommandType = CommandType.StoredProcedure;

    using var reader = command.ExecuteReader();

    Console.WriteLine("\nTasks:");

    bool found = false;

    while (reader.Read())
    {
        found = true;
        int id = reader.GetInt32(0);
        string title = reader.GetString(1);
        string assignedTo = reader.GetString(2);
        bool completed = reader.GetBoolean(3);

        Console.WriteLine($"{id} - {title} - {assignedTo} - Completed: {completed}");
    }

    if (!found)
        Console.WriteLine("No tasks found");
}


// getting task by id
static void GetTaskById(SqlConnection connection, int id)
{
    using var command = new SqlCommand("dbo.usp_GetTaskById", connection);
    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    using var reader = command.ExecuteReader();

    if (reader.Read())
    {
        Console.WriteLine(
            $"{reader.GetInt32(0)} - {reader.GetString(1)} - " +
            $"{reader.GetString(2)} - Completed: {reader.GetBoolean(3)}");
    }
    else
    {
        Console.WriteLine("Task not found");
    }
}


// adding a new task
static void AddTask(SqlConnection connection)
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

    using var command = new SqlCommand("dbo.usp_AddTask", connection);
    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
    command.Parameters.Add("@AssignedTo", SqlDbType.NVarChar, 100).Value = assignedTo;

    int newId = Convert.ToInt32(command.ExecuteScalar());

    Console.WriteLine($"Task added successfully. New ID: {newId}");
}


// completing a task
static void CompleteTask(SqlConnection connection)
{
    Console.Write("Enter task id to complete: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Enter a valid id");
        return;
    }

    using var command = new SqlCommand("dbo.usp_CompleteTask", connection);
    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    // procedure returns how many rows were updated
    int rows = Convert.ToInt32(command.ExecuteScalar());

    if (rows > 0)
        Console.WriteLine("Task marked as completed");
    else
        Console.WriteLine("Task not found");
}


// deleting a task
static void DeleteTask(SqlConnection connection)
{
    Console.Write("Enter task id to delete: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Enter a valid id");
        return;
    }

    // confirm before deleting anything
    Console.Write("Type DELETE to confirm: ");
    string confirm = Console.ReadLine()?.Trim() ?? "";

    if (confirm != "DELETE")
    {
        Console.WriteLine("Delete cancelled");
        return;
    }

    using var command = new SqlCommand("dbo.usp_DeleteTask", connection);
    command.CommandType = CommandType.StoredProcedure;

    command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

    int rows = Convert.ToInt32(command.ExecuteScalar());

    if (rows > 0)
        Console.WriteLine("Task deleted successfully");
    else
        Console.WriteLine("Task not found");
}
