# Car Shop Managment System

ASP.NET Core 8 MVC + Identity + EF Core + SQL Server

## Quick start
1) Open terminal at `CarShopManagmentSystem/CarShopManagmentSystem.Web`
2) Update `appsettings.json` connection string to match your SQL Server.
3) Install EF tool if needed: `dotnet tool install --global dotnet-ef`
4) Restore & build: `dotnet restore`
5) Create DB: `dotnet ef migrations add InitialCreate && dotnet ef database update`
6) Run: `dotnet run`
7) Login with admin: `admin@carshop.test` / `Admin#123` (change before delivery)
