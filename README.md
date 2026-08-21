# AfterBirthHelp

A volunteer-coordination app for matching people seeking help with volunteers
who provide services, tracking requests, and reporting on hours donated.

## Two ways to run this

| | Platform | What you get |
|---|---|---|
| **[WebApi/](WebApi/)** | macOS, Linux, Windows | Cross-platform port: a Web API + browser UI, backed by a local SQLite file. Recommended unless you specifically need the original desktop app. |
| **GUI / API / BLL / DAL / DTO** (this folder) | Windows only | The original .NET Framework 4.7.2 solution: WinForms desktop app, ASP.NET Web API, Entity Framework 6, SQL Server LocalDB. |

The two are independent — `WebApi/` doesn't touch or depend on the original
projects. It re-implements the same data model and business logic so you can
exercise the app without a Windows machine.

## Running on macOS / Linux

```
cd WebApi
dotnet run
```

See [WebApi/README.md](WebApi/README.md) for details, prerequisites, and the
full list of endpoints/UI screens.

## Running the original solution (Windows only)

WinForms and the classic ASP.NET Web API stack (`System.Web`, IIS Express)
have no cross-platform runtime, and SQL Server LocalDB is Windows-only, so
this path requires an actual Windows machine or VM. `dotnet build` on
macOS/Linux fails outright for these projects (missing .NET Framework 4.7.2
reference assemblies and Visual Studio-only build targets) — that's expected,
not a bug to fix.

### Prerequisites
- Windows with .NET Framework 4.7.2 (or the matching Developer Pack)
- Visual Studio with the .NET desktop development + ASP.NET/web development
  workloads (recommended — the API project's `.csproj` conditionally imports
  Visual Studio's web targets, so a plain CLI build without VS installed
  will fail on the same imports that failed above)
- SQL Server LocalDB (`(LocalDB)\MSSQLLocalDB`), or SQL Server
  Express/another instance if you'd rather not use LocalDB

### Configuration
Entity Framework looks for a connection string named
`VolunteerOrganizationEntities` at runtime. `GUI/App.config` defines it,
pointing at `VolunteerOrganization.mdf` in the repo root via LocalDB. If you
move the `.mdf` file or want a different SQL Server instance, update that
connection string (and the matching one in `DAL/App.Config` if you rely on
DAL's own config directly).

### Build & run
1. Open `AfterBirthHelp.sln` in Visual Studio and restore NuGet packages, or
   run `dotnet build` from a Windows machine with the prerequisites above.
2. Run the desktop GUI: `GUI\bin\Debug\GUI.exe`.

### Troubleshooting
- **"No connection string named VolunteerOrganizationEntities could be
  found"** — rebuild the GUI project so `GUI.exe.config` picks up the
  connection string from `GUI/App.config`, and confirm the `.mdf` path in
  that connection string actually exists on your machine.
- **`Microsoft.WebApplication.targets` not found** — install the Visual
  Studio Web Development workload, or build the `API` project from Visual
  Studio instead of the bare CLI.
