# Dukkan

Target framework: .NET 10.0

Restore and build from the solution folder:

```powershell
dotnet restore .\Dukkan.slnx
dotnet build .\Dukkan.slnx
```

Create and update the database:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef migrations add InitialCreate --project Infrastructure.Dukkan --startup-project Api.Dukkan
dotnet ef database update --project Infrastructure.Dukkan --startup-project Api.Dukkan
```

The SQL Server connection string is in `Api.Dukkan/appsettings.json`.
