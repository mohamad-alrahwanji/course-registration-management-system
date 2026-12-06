USE CourseRegistrationDB;
GO

INSERT INTO Flag (FlagNo, Description)
VALUES ('0000', 'Success');
GO

INSERT INTO Flag (FlagNo, Description)
VALUES
    ('0100', 'Username already exists.'),
    ('0101', 'Invalid username or password.'),
    ('0102', 'This account is inactive.'),

    ('0200', 'Course code already exists.'),
    ('0201', 'Course name already exists.'),

    ('0300', 'This instructor already has another class at this time.'),

    ('0400', 'You are already registered for this class.'),
    ('0401', 'You are already registered in another class for this course.'),
    ('0402', 'This class overlaps with another class in your schedule.'),
    ('0403', 'Class is no longer available.'),

    ('0500', 'Email is already in use.'),
    ('0501', 'Student number is taken.');
GO