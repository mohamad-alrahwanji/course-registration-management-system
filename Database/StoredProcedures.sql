USE CourseRegistrationDB;
GO

CREATE OR ALTER FUNCTION dbo.SchedulesOverlap
(
    @FirstSchedule NVARCHAR(50),
    @SecondSchedule NVARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    DECLARE @FirstSpace INT = CHARINDEX(' ', @FirstSchedule);
    DECLARE @SecondSpace INT = CHARINDEX(' ', @SecondSchedule);

    DECLARE @FirstDays NVARCHAR(50) =
        LEFT(@FirstSchedule, @FirstSpace - 1);

    DECLARE @SecondDays NVARCHAR(50) =
        LEFT(@SecondSchedule, @SecondSpace - 1);

    IF NOT EXISTS (
        SELECT 1
        FROM STRING_SPLIT(@FirstDays, '/') A
        INNER JOIN STRING_SPLIT(@SecondDays, '/') B
            ON A.value = B.value
    )
        RETURN 0;

    DECLARE @FirstTimes NVARCHAR(50) =
        SUBSTRING(@FirstSchedule, @FirstSpace + 1, 50);

    DECLARE @SecondTimes NVARCHAR(50) =
        SUBSTRING(@SecondSchedule, @SecondSpace + 1, 50);

    DECLARE @FirstSeparator INT = CHARINDEX(' - ', @FirstTimes);
    DECLARE @SecondSeparator INT = CHARINDEX(' - ', @SecondTimes);

    DECLARE @FirstStart TIME =
        CONVERT(TIME, LEFT(@FirstTimes, @FirstSeparator - 1));

    DECLARE @FirstEnd TIME =
        CONVERT(TIME, SUBSTRING(@FirstTimes, @FirstSeparator + 3, 50));

    DECLARE @SecondStart TIME =
        CONVERT(TIME, LEFT(@SecondTimes, @SecondSeparator - 1));

    DECLARE @SecondEnd TIME =
        CONVERT(TIME, SUBSTRING(@SecondTimes, @SecondSeparator + 3, 50));

    IF @FirstStart < @SecondEnd AND @FirstEnd > @SecondStart
        RETURN 1;

    RETURN 0;
END;
GO

CREATE OR ALTER PROCEDURE SP_UserValidate
    @UserId INT,
    @Username NVARCHAR(50),
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF EXISTS (
        SELECT 1
        FROM Users
        WHERE Username = @Username
          AND Id <> @UserId
    )
    BEGIN
        SET @FlagNo = '0100'; -- Username already exists
        RETURN;
    END
END;
GO

CREATE OR ALTER PROCEDURE SP_CourseValidate
    @CourseId INT,
    @CourseCode CHAR(5),
    @CourseName NVARCHAR(100),
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF EXISTS (
        SELECT 1
        FROM Courses
        WHERE CourseCode = @CourseCode
          AND Id <> @CourseId
    )
    BEGIN
        SET @FlagNo = '0200'; -- Duplicate course code
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM Courses
        WHERE CourseName = @CourseName
          AND Id <> @CourseId
    )
    BEGIN
        SET @FlagNo = '0201'; -- Duplicate course name
        RETURN;
    END
END;
GO

CREATE OR ALTER PROCEDURE SP_ClassValidate
    @ClassId INT,
    @Instructor NVARCHAR(50),
    @StartDate DATE,
    @EndDate DATE,
    @Schedule NVARCHAR(50),
    @IsActive BIT,
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF EXISTS (
        SELECT 1
        FROM Classes
        WHERE Id <> @ClassId
          AND @IsActive = 1
          AND IsActive = 1
          AND LOWER(Instructor) = LOWER(@Instructor)
          AND @StartDate <= EndDate
          AND @EndDate >= StartDate
          AND dbo.SchedulesOverlap(Schedule, @Schedule) = 1
    )
    BEGIN
        SET @FlagNo = '0300'; -- Instructor schedule conflict
        RETURN;
    END
END;
GO

CREATE OR ALTER PROCEDURE SP_RegistrationValidate
    @StudentId INT,
    @ClassId INT,
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF EXISTS (
        SELECT 1
        FROM Registrations
        WHERE StudentId = @StudentId
          AND ClassId = @ClassId
          AND Status = 'Active'
    )
    BEGIN
        SET @FlagNo = '0400'; -- Duplicate class registration
        RETURN;
    END
    
    DECLARE @CourseId INT;

    SELECT @CourseId = CourseId
    FROM Classes
    WHERE Id = @ClassId;

    IF EXISTS (
    SELECT 1
    FROM Registrations
    INNER JOIN Classes
        ON Registrations.ClassId = Classes.Id
    WHERE Registrations.StudentId = @StudentId
      AND Registrations.Status = 'Active'
      AND Classes.CourseId = @CourseId
    )
    BEGIN
        SET @FlagNo = '0401'; -- Duplicate course registration
        RETURN;
    END

    DECLARE @SelectedSchedule NVARCHAR(50);

    SELECT @SelectedSchedule = Schedule
    FROM Classes
    WHERE Id = @ClassId;

    IF EXISTS (
        SELECT 1
        FROM Registrations
        INNER JOIN Classes
            ON Registrations.ClassId = Classes.Id
        WHERE Registrations.StudentId = @StudentId
          AND Registrations.Status = 'Active'
          AND dbo.SchedulesOverlap(Classes.Schedule, @SelectedSchedule) = 1
    )
    BEGIN
        SET @FlagNo = '0402'; -- Schedule conflict
        RETURN;
    END

    IF NOT EXISTS (
        SELECT 1
        FROM Classes
        WHERE Id = @ClassId
          AND IsActive = 1
          AND Capacity > (
              SELECT COUNT(*)
              FROM Registrations
              WHERE ClassId = @ClassId
                AND Status = 'Active'
          )
    )
    BEGIN
        SET @FlagNo = '0403'; -- Class is no longer available
        RETURN;
    END
END;
GO

CREATE OR ALTER PROCEDURE SP_StudentValidate
    @StudentId INT,
    @UserId INT,
    @Email NVARCHAR(100),
    @Username NVARCHAR(50),
    @StudentNumber CHAR(10),
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF EXISTS (
        SELECT 1
        FROM Students
        WHERE Email = @Email
          AND Id <> @StudentId
    )
    BEGIN
        SET @FlagNo = '0500'; -- Email already in use
        RETURN;
    END

    EXEC SP_UserValidate
        @UserId = @UserId,
        @Username = @Username,
        @FlagNo = @FlagNo OUTPUT;

    IF @FlagNo <> '0000'
    BEGIN
        RETURN;
    END

   IF EXISTS (
        SELECT 1
        FROM Students
        WHERE StudentNumber = @StudentNumber
          AND Id <> @StudentId
    )
    BEGIN
        SET @FlagNo = '0501'; -- Student number is taken
        RETURN;
    END
END;
GO

CREATE OR ALTER PROCEDURE SP_LoginValidate
    @Username NVARCHAR(50),
    @FlagNo NVARCHAR(50) OUTPUT
AS
BEGIN
    SET @FlagNo = '0000';

    IF NOT EXISTS (
        SELECT 1
        FROM Users
        WHERE Username = @Username
    )
    BEGIN
        SET @FlagNo = '0101'; -- Invalid username or password
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM Users
        WHERE Username = @Username
          AND IsActive = 0
    )
    BEGIN
        SET @FlagNo = '0102'; -- Inactive account
        RETURN;
    END
END;
GO