# Web Farmer Product Manager

Manages farmers, products and user roles with ASP.NET Identity, product filtering and database-backed CRUD.

## Implemented behavior and limitations

Manages farmers, products and user roles with ASP.NET Identity, product filtering and database-backed CRUD.

Sustainable-farming hub, energy marketplace, training and community sections are coming-soon UI; email delivery requires configuration. Live database/storage workflows were not exercised because external services and local credentials were not supplied.

## Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net9.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `AgriEnergyConnectPOE/Program.cs`.

## Important structure

- `AgriEnergyConnectPOE.sln`
- `AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj`
- `AgriEnergyConnectPOE/Controllers/`
- `AgriEnergyConnectPOE/Areas/Identity/Pages/`
- `AgriEnergyConnectPOE/Models/`
- `AgriEnergyConnectPOE/Data/`
- `AgriEnergyConnectPOE/Views/`

## Prerequisites and setup

Install a .NET SDK compatible with the target framework listed above.  Clone the repository and run commands from its root.

### Restore dependencies

```powershell
dotnet restore "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj"
```

Declared dependencies:

- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` 9.0.2
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 9.0.4
- `Microsoft.AspNetCore.Identity.UI` 9.0.2
- `Microsoft.EntityFrameworkCore` 9.0.4
- `Microsoft.EntityFrameworkCore.Sqlite` 9.0.0
- `Microsoft.EntityFrameworkCore.SqlServer` 9.0.4
- `Microsoft.EntityFrameworkCore.Tools` 9.0.4
- `Microsoft.VisualStudio.Web.CodeGeneration.Design` 9.0.0

### Build

```powershell
dotnet build "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj"
```

### Tests

No automated test project is included. A successful build is not a functional test.

### Run

```powershell
dotnet run --project "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj" --no-launch-profile
```

## Environment and local configuration

- `ConnectionStrings__DefaultConnection`: supply a local value.

Configuration files: `AgriEnergyConnectPOE/appsettings.Development.json`, `AgriEnergyConnectPOE/appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:ConnectionStrings__DefaultConnection = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

## Database, datasets and external systems

Requires a locally provisioned SQL Server database and your own connection string. Original machine database locations and credentials are excluded.

Included migrations:
- `AgriEnergyConnectPOE/Migrations/20250513160455_InitialCreate.cs`
- `AgriEnergyConnectPOE/Migrations/20250513214848_AddFarmerIdToAppUser.cs`

Install the matching major version of the `dotnet-ef` tool, then run `dotnet ef database update --project "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj"`.

## Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

## Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.
