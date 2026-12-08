# RiVlerësim

RiVlerësim is an ASP.NET Core MVC application for creating surveys, managing projects and categories, and reviewing survey results.

## Requirements

- .NET 5 SDK
- SQL Server or SQL Server LocalDB

> .NET 5 is out of support. Plan an upgrade to a supported .NET release before deploying this application to production.

## Run locally

1. Restore and build the solution:

   ```powershell
   dotnet restore Survey.Web.sln
   dotnet build Survey.Web.sln
   ```

2. Configure the database connection in `Survey.Web/appsettings.Development.json` or with user secrets.
3. If you use Google sign-in, configure `Authentication:Google:ClientId` and `Authentication:Google:ClientSecret`. Google sign-in is disabled when either value is missing.
4. To import users, configure `AppSettings:DefaultEmail` and `AppSettings:DefaultLink`. The application generates a unique temporary password for each imported account and emails it to that account.
5. To send email, configure `MailJet:ApiKey`, `MailJet:SecretKey`, and `MailJet:Email`.

For local development, store private values with the .NET User Secrets tool from the `Survey.Web` directory (a user-secrets ID is already configured), for example:

```powershell
dotnet user-secrets set "Authentication:Google:ClientId" "<Google client ID>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<Google client secret>"
dotnet user-secrets set "MailJet:ApiKey" "<Mailjet API key>"
dotnet user-secrets set "MailJet:SecretKey" "<Mailjet secret key>"
dotnet user-secrets set "MailJet:Email" "<verified sender email>"
dotnet user-secrets set "AppSettings:DefaultEmail" "@example.org"
dotnet user-secrets set "AppSettings:DefaultLink" "https://localhost:5001/"
```

In deployed environments, provide credentials through the hosting platform's secret store or environment variables rather than committing them.
