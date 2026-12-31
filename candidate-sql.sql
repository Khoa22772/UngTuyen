IF DB_ID(N'Candidates') IS NULL CREATE DATABASE Candidates;
GO
USE Candidates;
GO
-- Lưu ý: chạy lại file sẽ XÓA 4 bảng này và tạo lại dữ liệu mẫu
DROP TABLE IF EXISTS CandidateSkill, Job, Candidate, Skill;
GO
CREATE TABLE Candidate (
    CVNo INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    EmailAddress NVARCHAR(100) NOT NULL UNIQUE,
    WorkExperienceYear INT NULL,
    ExpectedSalary DECIMAL(18,2) NULL
);
CREATE TABLE Skill (
    SkillNo INT IDENTITY(1,1) PRIMARY KEY,
    SkillName NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE CandidateSkill (
    CVNo INT NOT NULL REFERENCES Candidate(CVNo) ON DELETE CASCADE,
    SkillNo INT NOT NULL REFERENCES Skill(SkillNo) ON DELETE CASCADE,
    PRIMARY KEY (CVNo, SkillNo)
);
CREATE TABLE Job (
    JobId INT IDENTITY(1,1) PRIMARY KEY,
    JobTitle NVARCHAR(100) NOT NULL,
    JobDescription NVARCHAR(MAX) NULL,
    RequiredSkillId INT NOT NULL REFERENCES Skill(SkillNo),
    RequiredExperience INT NOT NULL,
    RequiredMaxSalary DECIMAL(18,2) NOT NULL
);
GO
SET IDENTITY_INSERT Candidate ON;
INSERT INTO Candidate (CVNo, FullName, EmailAddress, WorkExperienceYear, ExpectedSalary) VALUES
 (0, N'Nguyễn Văn A', N'a@gmail.com', 2, 5000),
 (1, N'Nguyễn Văn B', N'b@gmail.com', 3, 6000),
 (2, N'Nguyễn Văn C', N'c@gmail.com', 5, 6000),
 (3, N'Nguyễn Văn D', N'd@gmail.com', 4, 3000),
 (4, N'Nguyễn Văn E', N'e@gmail.com', NULL, NULL);
SET IDENTITY_INSERT Candidate OFF;

SET IDENTITY_INSERT Skill ON;
INSERT INTO Skill (SkillNo, SkillName) VALUES
 (9, N'C#'), (10, N'Java'), (11, N'Spring Boot (Java)'),
 (12, N'Python'), (13, N'HTML, CSS, Javascript'), (14, N'AI'),
 (15, N'Data Analysis'), (16, N'iOS app development (Swift)'),
 (17, N'Android app development (Kotlin)');
SET IDENTITY_INSERT Skill OFF;

INSERT INTO CandidateSkill (CVNo, SkillNo) VALUES
 (0,9), (0,11), (1,9), (1,10), (2,12), (2,13),
 (3,10), (3,11), (4,10), (4,12), (4,13);

INSERT INTO Job (JobTitle, JobDescription, RequiredSkillId, RequiredExperience, RequiredMaxSalary) VALUES
 (N'Senior Full Stack Developer C#', N'Lập trình C#', 9, 1, 7000),
 (N'Chuyên viên lập trình Web', N'Lập trình HTML, CSS, Javascript', 13, 2, 7000);
GO
