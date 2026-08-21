# AfterBirthHelp.Api (cross-platform port)

The original solution (`API`, `GUI`, `BLL`, `DAL`, `DTO` at the repo root) is
.NET Framework 4.7.2: WinForms + ASP.NET Web API (System.Web/IIS Express) +
Entity Framework 6 against a SQL Server LocalDB `.mdf` file. None of that can
run on macOS/Linux — WinForms and System.Web have no cross-platform runtime,
and LocalDB is Windows-only.

This folder is a minimal ASP.NET Core (net8.0) Web API that reproduces the
same data model and business logic (the SQL functions/stored procedures and
the BLL methods used by the three WinForms screens), backed by a local SQLite
file instead of SQL Server LocalDB. It's additive — the original projects are
untouched.

## Run it

```
export PATH="$HOME/.dotnet:$PATH"   # if dotnet isn't already on PATH
cd WebApi
dotnet run
```

On first run it creates `afterbirthhelp.db` (SQLite) next to the project and
seeds a few volunteers/services/requests so the results are meaningful. Port
is printed on startup (default `5261`).

- `http://localhost:<port>/` — a small browser UI (`wwwroot/index.html`)
  with one tab per original WinForms screen (Requests, Service, Volunteers),
  each wired to the matching endpoint below.
- `http://localhost:<port>/swagger` — interactive API explorer, if you'd
  rather hit endpoints directly (curl/Postman/etc.):
  - `GET /api/volunteers`
  - `GET /api/services/{serviceId}/stats`
  - `GET /api/services/{serviceId}/top-volunteer`
  - `GET /api/services/{serviceId}/sufficient-hours?month=&year=`
  - `GET /api/volunteers/{id}/remaining-hours`
  - `GET /api/volunteers/{id}/monthly-hours`
  - `GET /api/volunteers/{id}/exclusive-service-count`
  - `GET /api/volunteers/{id}/upcoming-requests`
  - `GET /api/volunteers/per-address-this-month`
  - `GET /api/seekingservices/most-pending`

## What's not ported

The WinForms desktop GUI itself isn't reproduced pixel-for-pixel — it's
Windows-only and out of scope for "runs on this Mac." Every interaction the
GUI's three forms supported is available from the browser UI or the API
endpoints above instead.

## Delete the SQLite db to reset

```
rm afterbirthhelp.db afterbirthhelp.db-shm afterbirthhelp.db-wal
```

It gets recreated and reseeded on the next `dotnet run`.
