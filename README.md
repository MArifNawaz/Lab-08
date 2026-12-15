# Lab 08 - ASP.NET Core Razor Pages CRUD with Repository Design Pattern

This lab demonstrates a **CRUD** application using **ASP.NET Core Razor Pages**, **Entity Framework Core (SQL Server)**, and the **Repository Design Pattern**.

## Video Reference
- [ASP.net Core Razor CRUD Repository Design Pattern](https://youtu.be/Mzmxhs-Ud7Q?si=1Uc3rdxal09_KSCY)  
  Channel: Institute Of Programming Languages

## Objective
To build a Razor Pages CRUD application while separating data-access logic using the Repository Design Pattern.

## Technologies Used
- ASP.NET Core Razor Pages (.NET 10)
- Entity Framework Core
- SQL Server (LocalDB / MSSQL)
- Repository Design Pattern

## Project Structure
```
Lab08/
├── Data/
│   └── AppDbContext.cs
├── Models/
│   └── Student.cs
├── Repositories/
│   ├── IStudentRepository.cs
│   └── StudentRepository.cs
├── Pages/
│   ├── Students/
│   │   ├── Index.cshtml / .cs
│   │   ├── Create.cshtml / .cs
│   │   ├── Edit.cshtml / .cs
│   │   ├── Details.cshtml / .cs
│   │   └── Delete.cshtml / .cs
│   └── Shared/_Layout.cshtml
├── Program.cs
├── appsettings.json
└── Lab08.csproj
```

## Repository Design Pattern
- **IStudentRepository** defines the data operations (GetAll, GetById, Add, Update, Delete).
- **StudentRepository** implements the interface using `AppDbContext`.
- Razor PageModels depend on `IStudentRepository` (not directly on `AppDbContext`), which reduces coupling and makes the code easier to maintain/test.

## Features (CRUD)
- Create a student
- View all students
- View student details
- Edit a student
- Delete a student

## Setup & Run

### 1. Configure Database
Update the connection string in `appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Lab08StudentsDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Apply Migrations
```bash
dotnet tool install --global dotnet-ef   # if not already installed
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Run the App
```bash
dotnet run
```

Open the URL shown in the console and navigate to **Students**.

## Notes
- Make sure SQL Server / LocalDB is installed and running before applying migrations.
- The repository is registered in `Program.cs` using dependency injection (`AddScoped<IStudentRepository, StudentRepository>()`).
