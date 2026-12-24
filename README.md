<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/banner-dark.png">
    <img src="docs/images/banner-light.png" width="820" alt="Farmer Product Manager: Manages farmers, products and user roles with ASP.NET Identity, product filtering and database-backed CRUD.">
  </picture>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-512bd4?logo=dotnet&logoColor=white" alt=".NET">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-6e7681" alt="ASP.NET Core">
</p>

<p align="center">
  <a href="#see-it-in-action">See it in action</a> ·
  <a href="#main-features">Features</a> ·
  <a href="#build-and-run">Build and run</a>
</p>

Manages farmers, products and user roles with ASP.NET Identity, product filtering and database-backed CRUD.

## See it in action

<p align="center">
  <img src="docs/images/demo.webp" width="760" alt="Animated walkthrough of the screens shown below">
</p>

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/home.png" width="400" alt="Home: The landing page."></td>
    <td align="center" width="50%"><img src="docs/screenshots/register.png" width="400" alt="Create an account: Pick a role while signing up."></td>
  </tr>
  <tr>
    <td align="center"><b>Home.</b> The landing page.</td>
    <td align="center"><b>Create an account.</b> Pick a role while signing up.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/products.png" width="400" alt="Products: Every product with its category, date and farmer."></td>
    <td align="center" width="50%"><img src="docs/screenshots/filter.png" width="400" alt="Filter: Narrow the list by farmer, category or date."></td>
  </tr>
  <tr>
    <td align="center"><b>Products.</b> Every product with its category, date and farmer.</td>
    <td align="center"><b>Filter.</b> Narrow the list by farmer, category or date.</td>
  </tr>
  <tr>
    <td align="center" width="50%"><img src="docs/screenshots/farmers.png" width="400" alt="Farmers: The farmers on record."></td>
    <td align="center" width="50%"><img src="docs/screenshots/users.png" width="400" alt="Manage users: Employees can see accounts and their roles."></td>
  </tr>
  <tr>
    <td align="center"><b>Farmers.</b> The farmers on record.</td>
    <td align="center"><b>Manage users.</b> Employees can see accounts and their roles.</td>
  </tr>
</table>

<details>
<summary><b>About these pictures</b></summary>

- The pictures come from the real pages, running on a local computer.
- The data came from a temporary local SQL Server database. All names, addresses and numbers in the pictures are made up.

</details>

## Main features

Manages farmers, products and user roles with ASP.NET Identity, product filtering and database-backed CRUD.

Sustainable-farming hub, energy marketplace, training and community sections are coming-soon UI; email delivery requires configuration.

## Build and run

### Prerequisites and setup

Install a .NET SDK compatible with the target framework listed in the technical notes.  Clone the repository and run commands from its root.

#### Restore dependencies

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

#### Build

```powershell
dotnet build "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj"
```

#### Tests

No automated test project is included. A successful build is not a functional test.

#### Run

```powershell
dotnet run --project "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj" --no-launch-profile
```

### Good to know

- The committed migrations are older than the current model, so `dotnet-ef database update` stops with a "pending changes" message. Run `dotnet-ef migrations add SyncModel` first, then the update.
- The Bootstrap and jQuery files these pages link to are not stored in this repository, so a fresh clone looks unstyled. The pictures use the standard copies from the .NET template. To get the same look, run `dotnet new mvc -o ../template` and copy its `wwwroot/lib` folder into the project's `wwwroot`.

<details>
<summary><b>Technical notes</b></summary>

### Technology and architecture

- Language: C#.
- Framework: ASP.NET Core MVC.
- Application type: Web application.
- Target framework(s): net9.0.
- Build system: .NET SDK / MSBuild.

HTTP requests flow through controllers/page handlers and their model/service classes.

Entry points: `AgriEnergyConnectPOE/Program.cs`.

### Important structure

- `AgriEnergyConnectPOE.sln`
- `AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj`
- `AgriEnergyConnectPOE/Controllers/`
- `AgriEnergyConnectPOE/Areas/Identity/Pages/`
- `AgriEnergyConnectPOE/Models/`
- `AgriEnergyConnectPOE/Data/`
- `AgriEnergyConnectPOE/Views/`

### Environment and local configuration

- `ConnectionStrings__DefaultConnection`: supply a local value.

Configuration files: `AgriEnergyConnectPOE/appsettings.Development.json`, `AgriEnergyConnectPOE/appsettings.json`. Replace placeholder values locally; use environment variables for secret values. ASP.NET Core maps double underscores in environment variable names to nested configuration keys.

Example (PowerShell):

```powershell
$env:ConnectionStrings__DefaultConnection = "REPLACE_WITH_LOCAL_CONFIGURATION"
```

### Database, datasets and external systems

Requires a locally provisioned SQL Server database and your own connection string. Original machine database locations and credentials are excluded.

Included migrations:
- `AgriEnergyConnectPOE/Migrations/20250513160455_InitialCreate.cs`
- `AgriEnergyConnectPOE/Migrations/20250513214848_AddFarmerIdToAppUser.cs`

Install the matching major version of the `dotnet-ef` tool, then run `dotnet ef database update --project "AgriEnergyConnectPOE/AgriEnergyConnectPOE.csproj"`.

### Verification

Build passed but no meaningful tests exist. Verified on Windows on 2026-09-10 using the declared project files. No automated test suite was present; compilation alone does not prove runtime behavior.

### Security and privacy

Original Git metadata, build output, dependency caches, user settings, deployment profiles and private signing material are excluded. Machine-specific configuration, embedded credentials and personal identifiers were removed or replaced where present. Required source, designer resources, migrations and assets remain in their original relative structure except privacy-safe identifier substitutions and companion-test grouping. Populate local credentials through the configuration described above; never commit real secrets. The ignore rules exclude local secret files. Third-party frontend assets are retained where the pages depend on them and marked as vendored.

</details>
