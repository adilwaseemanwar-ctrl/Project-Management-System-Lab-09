HOSPITAL MANAGEMENT SYSTEM
ASP.NET Core MVC + ADO.NET + SQL Server LocalDB

FEATURES
- View all patient records
- Add a patient record
- Edit/update patient information
- Delete a patient record
- Store patient name, age, gender, doctor name, visit date and treatment status

REQUIREMENTS
- Visual Studio 2022 or later with ASP.NET and web development workload
- .NET 10 SDK
- SQL Server LocalDB

DATABASE SETUP
1. Open SQL Server Management Studio (SSMS).
2. Open Database/HospitalManagementDB.sql.
3. Execute the script. It creates HospitalManagementDB and dbo.Patients.
4. If your SQL Server instance is not (LocalDB)\\MSSQLLocalDB, update
   ConnectionStrings:DefaultConnection in appsettings.json.

RUN
1. Open Hospital_Management_System.csproj in Visual Studio.
2. Restore NuGet packages.
3. Press F5 / Ctrl+F5.
4. The Patient Records page is the startup page.

The project follows the ASP.NET Core MVC structure and ADO.NET repository
pattern supplied in the Lab 09 Attendance Management System project.
