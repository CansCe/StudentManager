-- MySQL Database Setup Script for Student Management System
-- Database: student_management
-- This script creates a comprehensive database with larger dataset including scores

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

-- Create student table with Score column
CREATE TABLE student (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FullName VARCHAR(255) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Address VARCHAR(500) NOT NULL,
    ClassId INT,
    Score DECIMAL(5,2) NULL,
    FOREIGN KEY (ClassId) REFERENCES class(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert mock data for teachers (15 teachers)
INSERT INTO teacher (FullName, DateOfBirth) VALUES
('John Smith', '1980-05-15'),
('Emily Johnson', '1985-08-22'),
('Michael Brown', '1978-12-10'),
('Sarah Davis', '1982-03-25'),
('David Wilson', '1975-11-30'),
('Jennifer Martinez', '1983-07-18'),
('Robert Taylor', '1979-04-12'),
('Lisa Anderson', '1986-09-30'),
('James White', '1981-02-14'),
('Maria Garcia', '1984-06-08'),
('William Lee', '1977-10-22'),
('Patricia Harris', '1988-01-05'),
('Richard Clark', '1980-12-18'),
('Linda Lewis', '1982-08-03'),
('Joseph Walker', '1976-03-27');

-- Insert mock data for classes (20 classes)
INSERT INTO class (ClassName, Subject, TeacherId) VALUES
('Mathematics 101', 'Mathematics', 1),
('Mathematics 201', 'Mathematics', 1),
('English Literature', 'English', 2),
('English Composition', 'English', 2),
('Physics Advanced', 'Physics', 3),
('Physics Fundamentals', 'Physics', 3),
('Chemistry Basics', 'Chemistry', 4),
('Organic Chemistry', 'Chemistry', 4),
('History of World', 'History', 5),
('American History', 'History', 5),
('Computer Science', 'Computer Science', 6),
('Data Structures', 'Computer Science', 6),
('Biology Fundamentals', 'Biology', 7),
('Cell Biology', 'Biology', 7),
('Art Appreciation', 'Art', 8),
('Drawing Techniques', 'Art', 8),
('Physical Education', 'PE', 9),
('Health Education', 'Health', 10),
('Spanish Language', 'Foreign Language', 11),
('French Language', 'Foreign Language', 12);

-- Insert mock data for students (150 students with scores)
INSERT INTO student (FullName, DateOfBirth, Address, ClassId, Score) VALUES
-- Mathematics 101 (ClassId = 1)
('Alice Anderson', '2005-01-15', '123 Main Street, Springfield, IL 62701', 1, 95.50),
('Bob Baker', '2005-03-20', '456 Oak Avenue, Chicago, IL 60601', 1, 87.25),
('Charlie Clark', '2005-05-10', '789 Pine Road, Aurora, IL 60502', 1, 92.00),
('Diana Davis', '2005-07-05', '321 Elm Street, Naperville, IL 60540', 1, 78.75),
('Edward Evans', '2005-09-12', '654 Maple Drive, Joliet, IL 60431', 1, 88.50),
('Fiona Foster', '2005-11-18', '987 Cedar Lane, Rockford, IL 61101', 1, 91.25),
('George Green', '2006-02-25', '147 Birch Court, Elgin, IL 60120', 1, 85.00),
('Hannah Hill', '2006-04-30', '258 Spruce Way, Peoria, IL 61602', 1, 89.75),
('Ian Irving', '2006-06-15', '369 Willow Street, Champaign, IL 61820', 1, 94.00),
('Julia Jones', '2006-08-22', '741 Ash Avenue, Waukegan, IL 60085', 1, 82.50),

-- Mathematics 201 (ClassId = 2)
('Kevin King', '2004-10-08', '852 Poplar Road, Cicero, IL 60804', 2, 96.25),
('Laura Lee', '2004-12-14', '963 Chestnut Drive, Bloomington, IL 61701', 2, 90.00),
('Mark Miller', '2004-01-20', '159 Hickory Lane, Arlington Heights, IL 60004', 2, 88.75),
('Nancy Nelson', '2004-03-28', '357 Sycamore Court, Evanston, IL 60201', 2, 93.50),
('Oscar Olson', '2004-05-05', '468 Walnut Street, Schaumburg, IL 60193', 2, 86.25),
('Paula Parker', '2004-07-11', '579 Fir Avenue, Bolingbrook, IL 60440', 2, 91.00),
('Quinn Quinn', '2004-09-17', '680 Larch Road, Palatine, IL 60067', 2, 89.25),
('Rachel Roberts', '2004-11-23', '791 Hemlock Drive, Skokie, IL 60076', 2, 95.75),
('Steve Stewart', '2003-01-29', '802 Cypress Lane, Des Plaines, IL 60016', 2, 87.50),
('Tina Taylor', '2003-04-06', '913 Redwood Court, Orland Park, IL 60462', 2, 92.25),

-- English Literature (ClassId = 3)
('Victor Vega', '2005-06-12', '124 Oak Street, Tinley Park, IL 60477', 3, 88.00),
('Wendy White', '2005-08-19', '235 Maple Avenue, Oak Lawn, IL 60453', 3, 91.50),
('Xavier Xander', '2005-10-25', '346 Pine Road, Berwyn, IL 60402', 3, 85.75),
('Yara Young', '2005-12-31', '457 Elm Drive, Mount Prospect, IL 60056', 3, 90.25),
('Zachary Zane', '2006-03-08', '568 Cedar Lane, Normal, IL 61761', 3, 94.50),
('Amy Adams', '2006-05-14', '679 Birch Court, Wheaton, IL 60187', 3, 87.00),
('Brian Brown', '2006-07-20', '780 Spruce Way, Hoffman Estates, IL 60169', 3, 89.50),
('Cathy Chen', '2006-09-26', '891 Willow Street, Oak Park, IL 60301', 3, 93.25),
('Daniel Diaz', '2006-12-02', '902 Ash Avenue, Downers Grove, IL 60515', 3, 86.75),
('Emma Evans', '2007-02-08', '103 Poplar Road, Glenview, IL 60025', 3, 92.00),

-- English Composition (ClassId = 4)
('Frank Fisher', '2005-04-15', '214 Chestnut Drive, Lombard, IL 60148', 4, 88.25),
('Grace Green', '2005-06-21', '325 Hickory Lane, Buffalo Grove, IL 60089', 4, 91.75),
('Henry Harris', '2005-08-27', '436 Sycamore Court, Bartlett, IL 60103', 4, 85.00),
('Iris Ingram', '2005-11-02', '547 Walnut Street, Urbana, IL 61801', 4, 90.50),
('Jack Jackson', '2006-01-08', '658 Fir Avenue, Carol Stream, IL 60188', 4, 94.25),
('Kelly Kim', '2006-03-16', '769 Larch Road, Crystal Lake, IL 60014', 4, 87.75),
('Liam Lee', '2006-05-22', '870 Hemlock Drive, Romeoville, IL 60446', 4, 89.00),
('Maya Moore', '2006-07-28', '981 Cypress Lane, Plainfield, IL 60544', 4, 93.75),
('Noah Nelson', '2006-10-03', '192 Redwood Court, St. Charles, IL 60174', 4, 86.50),
('Olivia Owens', '2006-12-09', '203 Oak Street, Geneva, IL 60134', 4, 92.50),

-- Physics Advanced (ClassId = 5)
('Peter Parker', '2004-02-14', '314 Maple Avenue, Batavia, IL 60510', 5, 95.00),
('Quincy Quinn', '2004-04-20', '425 Pine Road, McHenry, IL 60050', 5, 88.75),
('Rosa Rivera', '2004-06-26', '536 Elm Drive, DeKalb, IL 60115', 5, 91.25),
('Sam Smith', '2004-09-01', '647 Cedar Lane, Woodstock, IL 60098', 5, 87.00),
('Tara Thompson', '2004-11-07', '758 Birch Court, Belvidere, IL 61008', 5, 94.50),
('Uma Upton', '2003-01-13', '869 Spruce Way, Freeport, IL 61032', 5, 89.25),
('Vince Vaughn', '2003-03-21', '970 Willow Street, Dixon, IL 61021', 5, 92.75),
('Willa West', '2003-05-27', '181 Ash Avenue, Sterling, IL 61081', 5, 86.25),
('Xander Xiong', '2003-08-02', '292 Poplar Road, Rock Island, IL 61201', 5, 90.00),
('Yuki Yamamoto', '2003-10-08', '303 Chestnut Drive, Moline, IL 61265', 5, 93.00),

-- Physics Fundamentals (ClassId = 6)
('Zoe Zhang', '2005-12-14', '414 Hickory Lane, Peoria, IL 61602', 6, 88.50),
('Aaron Adams', '2006-02-20', '525 Sycamore Court, Bloomington, IL 61701', 6, 91.00),
('Bella Brown', '2006-04-28', '636 Walnut Street, Normal, IL 61761', 6, 85.75),
('Caleb Carter', '2006-07-04', '747 Fir Avenue, Champaign, IL 61820', 6, 89.50),
('Daisy Davis', '2006-09-10', '858 Larch Road, Urbana, IL 61801', 6, 94.25),
('Ethan Evans', '2006-11-16', '969 Hemlock Drive, Springfield, IL 62701', 6, 87.25),
('Faith Foster', '2007-01-22', '170 Cypress Lane, Decatur, IL 62521', 6, 92.00),
('Gavin Green', '2007-03-30', '281 Redwood Court, Rockford, IL 61101', 6, 86.75),
('Hazel Hill', '2007-06-05', '392 Oak Street, Aurora, IL 60502', 6, 90.25),
('Ivy Ingram', '2007-08-11', '403 Maple Avenue, Naperville, IL 60540', 6, 93.50),

-- Chemistry Basics (ClassId = 7)
('Jake Johnson', '2005-10-17', '514 Pine Road, Joliet, IL 60431', 7, 89.00),
('Kara Kim', '2005-12-23', '625 Elm Drive, Elgin, IL 60120', 7, 92.25),
('Leo Lee', '2006-02-28', '736 Cedar Lane, Waukegan, IL 60085', 7, 87.50),
('Mia Moore', '2006-05-06', '847 Birch Court, Cicero, IL 60804', 7, 91.75),
('Nate Nelson', '2006-07-12', '958 Spruce Way, Evanston, IL 60201', 7, 85.25),
('Owen Owens', '2006-09-18', '169 Willow Street, Schaumburg, IL 60193', 7, 94.00),
('Penny Parker', '2006-11-24', '270 Ash Avenue, Bolingbrook, IL 60440', 7, 88.75),
('Quinn Quick', '2007-01-30', '381 Poplar Road, Palatine, IL 60067', 7, 93.25),
('Ruby Rose', '2007-04-07', '492 Chestnut Drive, Skokie, IL 60076', 7, 86.00),
('Sean Smith', '2007-06-13', '503 Hickory Lane, Des Plaines, IL 60016', 7, 90.50),

-- Organic Chemistry (ClassId = 8)
('Tessa Taylor', '2004-08-19', '614 Sycamore Court, Orland Park, IL 60462', 8, 95.25),
('Ulysses Upton', '2004-10-25', '725 Walnut Street, Tinley Park, IL 60477', 8, 88.00),
('Vera Vega', '2004-12-31', '836 Fir Avenue, Oak Lawn, IL 60453', 8, 92.75),
('Wade Wilson', '2003-03-08', '947 Larch Road, Berwyn, IL 60402', 8, 87.25),
('Xara Xander', '2003-05-14', '158 Hemlock Drive, Mount Prospect, IL 60056', 8, 91.50),
('Yuki Yoshi', '2003-07-20', '269 Cypress Lane, Normal, IL 61761', 8, 89.75),
('Zane Zander', '2003-09-26', '370 Redwood Court, Wheaton, IL 60187', 8, 94.50),
('Aria Adams', '2003-12-02', '481 Oak Street, Hoffman Estates, IL 60169', 8, 86.50),
('Blake Brown', '2004-02-08', '592 Maple Avenue, Oak Park, IL 60301', 8, 90.25),
('Chloe Chen', '2004-04-15', '603 Pine Road, Downers Grove, IL 60515', 8, 93.00),

-- History of World (ClassId = 9)
('Derek Diaz', '2005-06-21', '714 Elm Drive, Glenview, IL 60025', 9, 88.50),
('Elena Evans', '2005-08-27', '825 Cedar Lane, Lombard, IL 60148', 9, 91.25),
('Felix Fisher', '2005-11-02', '936 Birch Court, Buffalo Grove, IL 60089', 9, 85.75),
('Gina Green', '2006-01-08', '147 Spruce Way, Bartlett, IL 60103', 9, 89.00),
('Hugo Harris', '2006-03-16', '258 Willow Street, Urbana, IL 61801', 9, 94.25),
('Isla Ingram', '2006-05-22', '369 Ash Avenue, Carol Stream, IL 60188', 9, 87.75),
('Jax Jackson', '2006-07-28', '470 Poplar Road, Crystal Lake, IL 60014', 9, 92.00),
('Kira Kim', '2006-10-03', '581 Chestnut Drive, Romeoville, IL 60446', 9, 86.25),
('Luca Lee', '2006-12-09', '692 Hickory Lane, Plainfield, IL 60544', 9, 90.75),
('Maya Moore', '2007-02-15', '703 Sycamore Court, St. Charles, IL 60174', 9, 93.50),

-- American History (ClassId = 10)
('Nora Nelson', '2005-04-23', '814 Walnut Street, Geneva, IL 60134', 10, 88.00),
('Oscar Olson', '2005-06-29', '925 Fir Avenue, Batavia, IL 60510', 10, 91.50),
('Piper Parker', '2005-09-04', '136 Larch Road, McHenry, IL 60050', 10, 87.25),
('Quinn Quick', '2005-11-10', '247 Hemlock Drive, DeKalb, IL 60115', 10, 94.00),
('Riley Rose', '2006-01-16', '358 Cypress Lane, Woodstock, IL 60098', 10, 89.50),
('Sage Smith', '2006-03-24', '469 Redwood Court, Belvidere, IL 61008', 10, 92.25),
('Tyler Taylor', '2006-05-30', '570 Oak Street, Freeport, IL 61032', 10, 86.75),
('Uma Upton', '2006-08-05', '681 Maple Avenue, Dixon, IL 61021', 10, 90.00),
('Violet Vega', '2006-10-11', '792 Pine Road, Sterling, IL 61081', 10, 93.75),
('Wyatt West', '2006-12-17', '803 Elm Drive, Rock Island, IL 61201', 10, 87.50),

-- Computer Science (ClassId = 11)
('Xara Xander', '2004-10-25', '914 Cedar Lane, Moline, IL 61265', 11, 96.00),
('Yuki Yoshi', '2004-12-31', '125 Birch Court, Peoria, IL 61602', 11, 89.25),
('Zane Zander', '2003-03-08', '236 Spruce Way, Bloomington, IL 61701', 11, 92.50),
('Aria Adams', '2003-05-14', '347 Willow Street, Normal, IL 61761', 11, 88.75),
('Blake Brown', '2003-07-20', '458 Ash Avenue, Champaign, IL 61820', 11, 95.25),
('Chloe Chen', '2003-09-26', '569 Poplar Road, Urbana, IL 61801', 11, 87.00),
('Derek Diaz', '2003-12-02', '670 Chestnut Drive, Springfield, IL 62701', 11, 91.75),
('Elena Evans', '2004-02-08', '781 Hickory Lane, Decatur, IL 62521', 11, 94.50),
('Felix Fisher', '2004-04-15', '892 Sycamore Court, Rockford, IL 61101', 11, 89.00),
('Gina Green', '2004-06-21', '903 Walnut Street, Aurora, IL 60502', 11, 93.25),

-- Data Structures (ClassId = 12)
('Hugo Harris', '2004-08-27', '114 Fir Avenue, Naperville, IL 60540', 12, 97.00),
('Isla Ingram', '2004-11-02', '225 Larch Road, Joliet, IL 60431', 12, 90.50),
('Jax Jackson', '2003-01-08', '336 Hemlock Drive, Elgin, IL 60120', 12, 93.75),
('Kira Kim', '2003-03-16', '447 Cypress Lane, Waukegan, IL 60085', 12, 88.25),
('Luca Lee', '2003-05-22', '558 Redwood Court, Cicero, IL 60804', 12, 96.50),
('Maya Moore', '2003-07-28', '669 Oak Street, Evanston, IL 60201', 12, 91.00),
('Nora Nelson', '2003-10-03', '770 Maple Avenue, Schaumburg, IL 60193', 12, 94.75),
('Oscar Olson', '2003-12-09', '881 Pine Road, Bolingbrook, IL 60440', 12, 87.50),
('Piper Parker', '2004-02-15', '992 Elm Drive, Palatine, IL 60067', 12, 92.25),
('Quinn Quick', '2004-04-22', '103 Cedar Lane, Skokie, IL 60076', 12, 95.00),

-- Biology Fundamentals (ClassId = 13)
('Riley Rose', '2005-06-28', '214 Birch Court, Des Plaines, IL 60016', 13, 88.75),
('Sage Smith', '2005-09-03', '325 Spruce Way, Orland Park, IL 60462', 13, 91.50),
('Tyler Taylor', '2005-11-09', '436 Willow Street, Tinley Park, IL 60477', 13, 86.00),
('Uma Upton', '2006-01-15', '547 Ash Avenue, Oak Lawn, IL 60453', 13, 94.25),
('Violet Vega', '2006-03-23', '658 Poplar Road, Berwyn, IL 60402', 13, 89.75),
('Wyatt West', '2006-05-29', '769 Chestnut Drive, Mount Prospect, IL 60056', 13, 92.50),
('Xara Xander', '2006-08-04', '870 Hickory Lane, Normal, IL 61761', 13, 87.25),
('Yuki Yoshi', '2006-10-10', '981 Sycamore Court, Wheaton, IL 60187', 13, 93.00),
('Zane Zander', '2006-12-16', '192 Walnut Street, Hoffman Estates, IL 60169', 13, 90.25),
('Aria Adams', '2007-02-22', '203 Fir Avenue, Oak Park, IL 60301', 13, 95.50),

-- Cell Biology (ClassId = 14)
('Blake Brown', '2004-12-22', '314 Larch Road, Downers Grove, IL 60515', 14, 89.00),
('Chloe Chen', '2003-03-01', '425 Hemlock Drive, Glenview, IL 60025', 14, 92.75),
('Derek Diaz', '2003-05-07', '536 Cypress Lane, Lombard, IL 60148', 14, 86.50),
('Elena Evans', '2003-07-13', '647 Redwood Court, Buffalo Grove, IL 60089', 14, 94.00),
('Felix Fisher', '2003-09-19', '758 Oak Street, Bartlett, IL 60103', 14, 88.25),
('Gina Green', '2003-11-25', '869 Maple Avenue, Urbana, IL 61801', 14, 91.25),
('Hugo Harris', '2004-02-01', '970 Pine Road, Carol Stream, IL 60188', 14, 93.50),
('Isla Ingram', '2004-04-08', '181 Elm Drive, Crystal Lake, IL 60014', 14, 87.75),
('Jax Jackson', '2004-06-14', '292 Cedar Lane, Romeoville, IL 60446', 14, 90.00),
('Kira Kim', '2004-08-20', '403 Birch Court, Plainfield, IL 60544', 14, 95.25),

-- Art Appreciation (ClassId = 15)
('Luca Lee', '2005-10-26', '514 Spruce Way, St. Charles, IL 60174', 15, 88.50),
('Maya Moore', '2005-12-31', '625 Willow Street, Geneva, IL 60134', 15, 91.00),
('Nora Nelson', '2006-03-08', '736 Ash Avenue, Batavia, IL 60510', 15, 85.75),
('Oscar Olson', '2006-05-14', '847 Poplar Road, McHenry, IL 60050', 15, 93.25),
('Piper Parker', '2006-07-20', '958 Chestnut Drive, DeKalb, IL 60115', 15, 89.50),
('Quinn Quick', '2006-09-26', '169 Hickory Lane, Woodstock, IL 60098', 15, 92.00),
('Riley Rose', '2006-12-02', '270 Sycamore Court, Belvidere, IL 61008', 15, 87.00),
('Sage Smith', '2007-02-08', '381 Walnut Street, Freeport, IL 61032', 15, 94.75),
('Tyler Taylor', '2007-04-16', '492 Fir Avenue, Dixon, IL 61021', 15, 90.25),
('Uma Upton', '2007-06-22', '503 Larch Road, Sterling, IL 61081', 15, 93.00),

-- Drawing Techniques (ClassId = 16)
('Violet Vega', '2005-08-28', '614 Hemlock Drive, Rock Island, IL 61201', 16, 89.75),
('Wyatt West', '2005-11-03', '725 Cypress Lane, Moline, IL 61265', 16, 92.50),
('Xara Xander', '2006-01-09', '836 Redwood Court, Peoria, IL 61602', 16, 86.25),
('Yuki Yoshi', '2006-03-17', '947 Oak Street, Bloomington, IL 61701', 16, 91.00),
('Zane Zander', '2006-05-23', '158 Maple Avenue, Normal, IL 61761', 16, 94.50),
('Aria Adams', '2006-07-29', '269 Pine Road, Champaign, IL 61820', 16, 88.00),
('Blake Brown', '2006-10-04', '370 Elm Drive, Urbana, IL 61801', 16, 93.25),
('Chloe Chen', '2006-12-10', '481 Cedar Lane, Springfield, IL 62701', 16, 87.50),
('Derek Diaz', '2007-02-16', '592 Birch Court, Decatur, IL 62521', 16, 90.75),
('Elena Evans', '2007-04-24', '603 Spruce Way, Rockford, IL 61101', 16, 95.00),

-- Physical Education (ClassId = 17)
('Felix Fisher', '2005-06-30', '714 Willow Street, Aurora, IL 60502', 17, 88.25),
('Gina Green', '2005-09-05', '825 Ash Avenue, Naperville, IL 60540', 17, 91.75),
('Hugo Harris', '2005-11-11', '936 Poplar Road, Joliet, IL 60431', 17, 85.50),
('Isla Ingram', '2006-01-17', '147 Chestnut Drive, Elgin, IL 60120', 17, 94.00),
('Jax Jackson', '2006-03-25', '258 Hickory Lane, Waukegan, IL 60085', 17, 89.25),
('Kira Kim', '2006-05-31', '369 Sycamore Court, Cicero, IL 60804', 17, 92.75),
('Luca Lee', '2006-08-06', '470 Walnut Street, Evanston, IL 60201', 17, 87.00),
('Maya Moore', '2006-10-12', '581 Fir Avenue, Schaumburg, IL 60193', 17, 93.50),
('Nora Nelson', '2006-12-18', '692 Larch Road, Bolingbrook, IL 60440', 17, 90.00),
('Oscar Olson', '2007-02-24', '703 Hemlock Drive, Palatine, IL 60067', 17, 95.25),

-- Health Education (ClassId = 18)
('Piper Parker', '2005-04-11', '814 Cypress Lane, Skokie, IL 60076', 18, 88.75),
('Quinn Quick', '2005-06-17', '925 Redwood Court, Des Plaines, IL 60016', 18, 91.25),
('Riley Rose', '2005-08-23', '136 Oak Street, Orland Park, IL 60462', 18, 86.75),
('Sage Smith', '2005-10-29', '247 Maple Avenue, Tinley Park, IL 60477', 18, 94.25),
('Tyler Taylor', '2005-12-04', '358 Pine Road, Oak Lawn, IL 60453', 18, 89.50),
('Uma Upton', '2006-02-10', '469 Elm Drive, Berwyn, IL 60402', 18, 92.00),
('Violet Vega', '2006-04-18', '570 Cedar Lane, Mount Prospect, IL 60056', 18, 87.75),
('Wyatt West', '2006-06-24', '681 Birch Court, Normal, IL 61761', 18, 93.00),
('Xara Xander', '2006-08-30', '792 Spruce Way, Wheaton, IL 60187', 18, 90.50),
('Yuki Yoshi', '2006-11-05', '803 Willow Street, Hoffman Estates, IL 60169', 18, 95.75),

-- Spanish Language (ClassId = 19)
('Zane Zander', '2004-12-12', '914 Ash Avenue, Oak Park, IL 60301', 19, 89.00),
('Aria Adams', '2003-02-18', '125 Poplar Road, Downers Grove, IL 60515', 19, 92.50),
('Blake Brown', '2003-04-26', '236 Chestnut Drive, Glenview, IL 60025', 19, 86.25),
('Chloe Chen', '2003-07-02', '347 Hickory Lane, Lombard, IL 60148', 19, 94.75),
('Derek Diaz', '2003-09-08', '458 Sycamore Court, Buffalo Grove, IL 60089', 19, 88.50),
('Elena Evans', '2003-11-14', '569 Walnut Street, Bartlett, IL 60103', 19, 91.75),
('Felix Fisher', '2004-01-20', '670 Fir Avenue, Urbana, IL 61801', 19, 87.25),
('Gina Green', '2004-03-28', '781 Larch Road, Carol Stream, IL 60188', 19, 93.50),
('Hugo Harris', '2004-06-03', '892 Hemlock Drive, Crystal Lake, IL 60014', 19, 90.00),
('Isla Ingram', '2004-08-09', '903 Cypress Lane, Romeoville, IL 60446', 19, 95.00),

-- French Language (ClassId = 20)
('Jax Jackson', '2004-10-15', '114 Redwood Court, Plainfield, IL 60544', 20, 88.25),
('Kira Kim', '2004-12-21', '225 Oak Street, St. Charles, IL 60174', 20, 92.00),
('Luca Lee', '2003-02-27', '336 Maple Avenue, Geneva, IL 60134', 20, 86.50),
('Maya Moore', '2003-05-05', '447 Pine Road, Batavia, IL 60510', 20, 94.25),
('Nora Nelson', '2003-07-11', '558 Elm Drive, McHenry, IL 60050', 20, 89.75),
('Oscar Olson', '2003-09-17', '669 Cedar Lane, DeKalb, IL 60115', 20, 91.50),
('Piper Parker', '2003-11-23', '770 Birch Court, Woodstock, IL 60098', 20, 87.00),
('Quinn Quick', '2004-01-29', '881 Spruce Way, Belvidere, IL 61008', 20, 93.75),
('Riley Rose', '2004-04-06', '992 Willow Street, Freeport, IL 61032', 20, 90.25),
('Sage Smith', '2004-06-12', '103 Ash Avenue, Dixon, IL 61021', 20, 95.50);

-- Verify data
SELECT 'Teachers:' AS Info;
SELECT * FROM teacher ORDER BY Id;

SELECT 'Classes:' AS Info;
SELECT c.*, t.FullName AS TeacherName FROM class c
LEFT JOIN teacher t ON c.TeacherId = t.Id
ORDER BY c.Id;

SELECT 'Students:' AS Info;
SELECT s.*, c.ClassName, c.Subject FROM student s
LEFT JOIN class c ON s.ClassId = c.Id
ORDER BY s.Id;

SELECT 'Students with Class and Teacher Info:' AS Info;
SELECT 
    s.Id AS StudentId,
    s.FullName AS StudentName,
    s.DateOfBirth AS StudentDOB,
    s.Address,
    s.Score,
    c.ClassName,
    c.Subject,
    t.FullName AS TeacherName
FROM student s
LEFT JOIN class c ON s.ClassId = c.Id
LEFT JOIN teacher t ON c.TeacherId = t.Id
ORDER BY s.Id;

SELECT 'Score Statistics:' AS Info;
SELECT 
    c.ClassName,
    COUNT(s.Id) AS StudentCount,
    AVG(s.Score) AS AverageScore,
    MIN(s.Score) AS MinScore,
    MAX(s.Score) AS MaxScore
FROM student s
LEFT JOIN class c ON s.ClassId = c.Id
WHERE s.Score IS NOT NULL
GROUP BY c.Id, c.ClassName
ORDER BY AverageScore DESC;
