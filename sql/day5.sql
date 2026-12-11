
-- day 5: sql server stored procedures

-- checking my database and tasks
SELECT DB_NAME() AS CurrentDatabase;
SELECT * FROM dbo.Tasks;
GO


-- procedure 1: get all tasks or filter by status
CREATE OR ALTER PROCEDURE dbo.usp_GetTasks
    @Completed BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Title, AssignedTo, Completed
    FROM dbo.Tasks
    WHERE @Completed IS NULL
       OR Completed = @Completed
    ORDER BY Id;
END;
GO


-- procedure 2: get task by id
CREATE OR ALTER PROCEDURE dbo.usp_GetTaskById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Title, AssignedTo, Completed
    FROM dbo.Tasks
    WHERE Id = @Id;
END;
GO


-- procedure 3: add new task
CREATE OR ALTER PROCEDURE dbo.usp_AddTask
    @Title NVARCHAR(200),
    @AssignedTo NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Tasks (Title, AssignedTo, Completed)
    VALUES (@Title, @AssignedTo, 0);

    -- get the new task id
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END;
GO


-- procedure 4: complete task
CREATE OR ALTER PROCEDURE dbo.usp_CompleteTask
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Tasks
    SET Completed = 1
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO


-- procedure 5: delete task
CREATE OR ALTER PROCEDURE dbo.usp_DeleteTask
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Tasks
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO


-- procedure 6: task summary
-- count how many tasks each person has
CREATE OR ALTER PROCEDURE dbo.usp_TaskSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        AssignedTo,
        COUNT(*) AS TaskCount
    FROM dbo.Tasks
    GROUP BY AssignedTo
    ORDER BY AssignedTo;
END;
GO


-- test all the read procedures

-- get all tasks
EXEC dbo.usp_GetTasks;

-- get task by id
EXEC dbo.usp_GetTaskById @Id = 1;

-- task summary
EXEC dbo.usp_TaskSummary;
GO


-- previous add/update/delete tests
-- keeping them commented so i dont change data again

-- EXEC dbo.usp_AddTask
--     @Title = N'Test Delete Task',
--     @AssignedTo = N'Sohan';

-- EXEC dbo.usp_CompleteTask @Id = 1;

-- EXEC dbo.usp_DeleteTask @Id = 2;
