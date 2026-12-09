# Local account and story-save setup

This branch adds ASP.NET Core Identity accounts and saves each signed-in user's current story scene in SQL Server. It uses the repository's existing JSON story files for narrative content; SQL Server stores accounts and the current node for the user's save.

## Configure a local SQL Server connection

Install/start SQL Server Express locally, then configure the connection string outside Git. From the `DNDWebApp` project directory, for a typical default Express instance run:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS;Database=DNDWebApp;Trusted_Connection=True;TrustServerCertificate=True"
```

For SQL Server LocalDB, the server portion is typically `(localdb)\\MSSQLLocalDB`. The app uses Windows integrated authentication; no SQL password needs to be stored. Ensure the Windows account running the app can create/use the database, or create the database and grant access first.

## Run locally

```powershell
dotnet restore
dotnet run
```

On first start, the local trial creates the Identity and story-progress schema with EF Core `EnsureCreated`. This is intentionally a fresh-database setup; `EnsureCreated` does not apply schema changes to an existing database. For production or ongoing schema changes, replace it with EF Core migrations.

Registration requires an email, a unique username, and a password of at least eight characters with uppercase, lowercase, and a digit. Login accepts only username and password. Invalid credentials produce the same generic error. Unauthenticated requests are redirected to the login page. Story choices are validated against the current saved scene before the user's progress is updated.

The connection string is stored in the developer's user-secrets store, not in `appsettings.json` or source control. User secrets are for local development and are not an encrypted production secret store.
