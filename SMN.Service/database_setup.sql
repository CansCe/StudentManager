-- MySQL Database Setup Script for Student Management System
-- Database: student_management

-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS student_management;
USE student_management;

-- Drop tables if they exist (in reverse order of dependencies)
DROP TABLE IF EXISTS student;
DROP TABLE IF EXISTS class;
DROP TABLE IF EXISTS teacher;

-- Create teacher table
CREATE TABLE teacher (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(255) NOT NULL,
    DateOfBirth DATE NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Create class table
CREATE TABLE class (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ClassName VARCHAR(255) NOT NULL,
    Subject VARCHAR(255) NOT NULL,
    TeacherId INT NOT NULL,
    FOREIGN KEY (TeacherId) REFERENCES teacher(Id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Create student table
CREATE TABLE student (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(255) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Address VARCHAR(500) NOT NULL,
    ClassId INT,
    FOREIGN KEY (ClassId) REFERENCES class(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert mock data for teachers
INSERT INTO teacher (FullName, DateOfBirth) VALUES
('John Smith', '1980-05-15'),
('Emily Johnson', '1985-08-22'),
('Michael Brown', '1978-12-10'),
('Sarah Davis', '1982-03-25'),
('David Wilson', '1975-11-30');

-- Insert mock data for classes
INSERT INTO class (ClassName, Subject, TeacherId) VALUES
('Mathematics 101', 'Mathematics', 1),
('English Literature', 'English', 2),
('Physics Advanced', 'Physics', 3),
('Chemistry Basics', 'Chemistry', 4),
('History of World', 'History', 5),
('Computer Science', 'Computer Science', 1),
('Biology Fundamentals', 'Biology', 4);

-- Insert mock data for students
INSERT INTO student (FullName, DateOfBirth, Address, ClassId) VALUES
('Alice Anderson', '2005-01-15', '123 Main Street, City, State 12345', 1),
('Bob Baker', '2005-03-20', '456 Oak Avenue, City, State 12345', 1),
('Charlie Clark', '2005-05-10', '789 Pine Road, City, State 12345', 2),
('Diana Davis', '2005-07-05', '321 Elm Street, City, State 12345', 2),
('Edward Evans', '2005-09-12', '654 Maple Drive, City, State 12345', 3),
('Fiona Foster', '2005-11-18', '987 Cedar Lane, City, State 12345', 3),
('George Green', '2006-02-25', '147 Birch Court, City, State 12345', 4),
('Hannah Hill', '2006-04-30', '258 Spruce Way, City, State 12345', 4),
('Ian Irving', '2006-06-15', '369 Willow Street, City, State 12345', 5),
('Julia Jones', '2006-08-22', '741 Ash Avenue, City, State 12345', 5),
('Kevin King', '2006-10-08', '852 Poplar Road, City, State 12345', 6),
('Laura Lee', '2006-12-14', '963 Chestnut Drive, City, State 12345', 6),
('Mark Miller', '2007-01-20', '159 Hickory Lane, City, State 12345', 7),
('Nancy Nelson', '2007-03-28', '357 Sycamore Court, City, State 12345', 7),
('Oscar Olson', '2007-05-05', '468 Walnut Street, City, State 12345', 1),
('Paula Parker', '2007-07-11', '579 Fir Avenue, City, State 12345', 2),
('Quinn Quinn', '2007-09-17', '680 Larch Road, City, State 12345', 3),
('Rachel Roberts', '2007-11-23', '791 Hemlock Drive, City, State 12345', 4),
('Steve Stewart', '2008-01-29', '802 Cypress Lane, City, State 12345', 5),
('Tina Taylor', '2008-04-06', '913 Redwood Court, City, State 12345', 6);

-- Verify data
SELECT 'Teachers:' AS Info;
SELECT * FROM teacher;

SELECT 'Classes:' AS Info;
SELECT * FROM class;

SELECT 'Students:' AS Info;
SELECT * FROM student;

SELECT 'Students with Class and Teacher Info:' AS Info;
SELECT 
    s.Id AS StudentId,
    s.FullName AS StudentName,
    s.DateOfBirth AS StudentDOB,
    s.Address,
    c.ClassName,
    c.Subject,
    t.FullName AS TeacherName
FROM student s
LEFT JOIN class c ON s.ClassId = c.Id
LEFT JOIN teacher t ON c.TeacherId = t.Id
ORDER BY s.Id;

