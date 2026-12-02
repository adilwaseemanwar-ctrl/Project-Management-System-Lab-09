CREATE DATABASE HospitalManagementDB;
GO
USE HospitalManagementDB;
GO
CREATE TABLE dbo.Patients
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PatientName NVARCHAR(100) NOT NULL,
    Age INT NOT NULL CHECK (Age BETWEEN 0 AND 120),
    Gender NVARCHAR(20) NOT NULL,
    DoctorName NVARCHAR(100) NOT NULL,
    VisitDate DATE NOT NULL,
    Status NVARCHAR(30) NOT NULL
        CHECK (Status IN ('Admitted', 'Discharged', 'Under Treatment'))
);
GO
INSERT INTO dbo.Patients (PatientName, Age, Gender, DoctorName, VisitDate, Status)
VALUES ('Ali Ahmed', 35, 'Male', 'Dr. Ahmed', CAST(GETDATE() AS DATE), 'Under Treatment');
GO
