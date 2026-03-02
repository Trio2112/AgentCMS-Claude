# Running the API

## Prerequisites

- .NET 8 SDK
- SQL Server Express on `.\SQLEXPRESS`
- (Once) `dotnet dev-certs https --trust`

## Commands

```bash
# Build
dotnet build

# Apply migrations (creates AgentCMSClaude DB if it doesn't exist)
dotnet ef database update

# Run
dotnet run
```

## URLs

- HTTP: `http://localhost:5000` (redirects to HTTPS)
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## Authentication in Swagger

Click the **Authorize** button (🔒) in Swagger UI and enter the `ApiKey` value from `appsettings.json`. This sends the `X-API-Key` header on all "Try it out" requests.

## Configuration

Key settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=.\\SQLEXPRESS;Database=AgentCMSClaude;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "ApiKey": "your-secret-api-key-here",
  "Assets": {
    "StorageRootPath": "C:\\cms-assets",
    "BaseUrl": "https://yourdomain.com/assets"
  }
}
```
