CREATE DATABASE OnlineExamDB;
GO
USE OnlineExamDB;

CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    Password NVARCHAR(100),
    Role NVARCHAR(20)
);

CREATE TABLE Exams (
    ExamId INT IDENTITY PRIMARY KEY,
    ExamName NVARCHAR(100),
    ExamDescription NVARCHAR(255),
    CreatedBy INT,
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Questions (
    QuestionId INT IDENTITY PRIMARY KEY,
    ExamId INT FOREIGN KEY REFERENCES Exams(ExamId),
    QuestionText NVARCHAR(500),
    OptionA NVARCHAR(255),
    OptionB NVARCHAR(255),
    OptionC NVARCHAR(255),
    OptionD NVARCHAR(255),
    CorrectOption CHAR(1)
);

CREATE TABLE StudentAnswers (
    AnswerId INT IDENTITY PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    ExamId INT FOREIGN KEY REFERENCES Exams(ExamId),
    QuestionId INT FOREIGN KEY REFERENCES Questions(QuestionId),
    SelectedOption CHAR(1)
);