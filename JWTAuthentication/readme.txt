JWT CONFIG 
1) Issuer - which identifies who created and signed the token allowing the receipient to verify its authenticity and integrity . You can use the application url
2) Audience - which ensures the token is sent to correct recipients . 
3) Key - strong  key used to generate the token signature . 
4) TokenValidityMins

steps : 
1) Define JWT Config in appsettings.json file
2) configure authentication and authorization middleware pipeline 
3) Add neccessary Jwt configuration in service collection
4) install below nuget package - 
              Microsoft.AspNetCore.Authentication.JwtBearer ,
              Microsoft.EntityFrameworkCore  - Entity Framework Core (EF Core) is a modern object-database mapper that lets you build a clean, portable, 
              and high-level data access layer with .NET (C#) across a variety of databases, including SQL Server (on-premises and Azure), SQLite, MySQL, 
              PostgreSQL, Oracle, and Azure Cosmos DB. It supports LINQ queries, change tracking, updates, and schema migrations.,
              Microsoft.EntityFrameworkCore.SqlServer - the EF Core database provider package for Microsoft SQL Server and Azure SQL.
              Microsoft.EntityFrameworkCore.Tools - 
              The Entity Framework Core tools help with design-time development tasks. They're primarily used to manage Migrations and to scaffold a DbContext and entity types by reverse engineering the schema of a database.
              This package, Microsoft.EntityFrameworkCore.Tools is for PowerShell tooling that works in the Visual Studio Package Manager Console (PMC).


**** scaffolfing process *******
1) run below command in terminal  -  dotnet tool install --global dotnet-ef
The most likely reason for this error is that the dotnet-ef global tool is not installed on your system or is not accessible from the command line.

2) create a table with proper column as per requirment which will be scaffolded in mentioned folder 
3) go to root project where all files are present and run below command - dotnet ef dbcontext scaffold "Server=.;Database=EmployeeDB;Trusted_Connection=True;Encrypt=False;" Microsoft.EntityFrameworkCore.SqlServer -o Data2 -c AppDbContext2 --force
4) run the application 

******user list ******
{
  "userName": "yogesh2001",
  "password": "Yogesh@2001",
  "email": "yogeshyewale2001@gmail.com"
}

{
  "username": "yogesh2001",
  "accessToken": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJuYW1lIjoieW9nZXNoMjAwMSIsIm5iZiI6MTc2MTQwNDk5NywiZXhwIjoxNzYxNDA1NTQ0LCJpYXQiOjE3NjE0MDQ5OTcsImlzcyI6Imh0dHBzOi8vbG9jYWxob3N0OjcwNDcvIiwiYXVkIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzA0Ny8ifQ.vVP5LQMAR0jE3pneZ_CkEXdr6xaOgQI0l9i-EGLdjzF3EoKaS3kEC24722El_-qMohqHu2fedbx7Vo69GdJUSQ",
  "expiresIn": 481
}

create table UserAccounts (Id int IDENTITY(1,1) PRIMARY KEY,UserName varchar(50) not null,Password VARCHAR(256) NOT NULL , Email varchar(100) not null, CreatedAt DATETIME DEFAULT GETDATE());


select * from UserAccounts ;




******Noted DB CRUD **********
1) create a model Note.cs & Add Dbset and initialize migration ( Add-Migration "Initial Migration")
2) 