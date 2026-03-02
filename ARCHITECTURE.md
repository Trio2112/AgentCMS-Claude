# AgentCMS Claude — Architecture & Design

## Overview

A headless CMS REST API built with .NET 8, Entity Framework Core, and SQL Server Express. Exposes three resources — **Sites**, **Pages**, and **Assets** — via a JSON REST API with Swagger UI.

---

## Project Structure

```
agentcms-claude.api/
├── Controllers/
│   ├── SitesController.cs       — CRUD for sites
│   ├── PagesController.cs       — CRUD for pages + slug-check endpoint
│   └── AssetsController.cs      — CRUD for assets (multipart file upload)
├── Models/                      — EF Core entity classes
│   ├── Site.cs
│   ├── Page.cs
│   └── Asset.cs
├── DTOs/                        — Request/response shapes (never expose entities directly)
│   ├── Sites/
│   │   ├── SiteCreateDto.cs
│   │   ├── SiteUpdateDto.cs
│   │   └── SiteResponseDto.cs
│   ├── Pages/
│   │   ├── PageCreateDto.cs
│   │   ├── PageUpdateDto.cs
│   │   └── PageResponseDto.cs
│   └── Assets/
│       ├── AssetCreateDto.cs
│       ├── AssetUpdateDto.cs
│       └── AssetResponseDto.cs
├── Data/
│   ├── AppDbContext.cs          — EF Core DbContext with entity config
│   └── Migrations/              — EF Core generated migrations
├── Repositories/                — Data access layer (EF Core)
│   ├── Interfaces/
│   │   ├── ISiteRepository.cs
│   │   ├── IPageRepository.cs
│   │   └── IAssetRepository.cs
│   ├── SiteRepository.cs
│   ├── PageRepository.cs
│   └── AssetRepository.cs
├── Services/                    — Business logic layer
│   ├── Interfaces/
│   │   ├── ISiteService.cs
│   │   ├── IPageService.cs
│   │   └── IAssetService.cs
│   ├── SiteService.cs
│   ├── PageService.cs
│   └── AssetService.cs
├── Mappings/
│   └── MappingProfile.cs        — AutoMapper entity ↔ DTO mappings
├── Middleware/
│   └── ApiKeyMiddleware.cs      — API key enforcement on write verbs
├── Helpers/
│   └── SlugHelper.cs            — Slug generation and normalization
├── Properties/
│   └── launchSettings.json      — Dev server ports
├── Program.cs                   — DI registration, middleware pipeline
├── appsettings.json             — Connection string, API key, asset config
└── appsettings.Development.json
```

---

## Database Schema

**SQL Server Express — database: `AgentCMSClaude`**

### Sites
| Column | Type | Notes |
|---|---|---|
| Id | int | PK, identity |
| Name | nvarchar(255) | Required |
| Domain | nvarchar(255) | Required |
| Description | nvarchar(max) | Nullable |
| CreatedAt | datetime2 | Required |
| UpdatedAt | datetime2 | Required |

### Pages
| Column | Type | Notes |
|---|---|---|
| Id | int | PK, identity |
| SiteId | int | FK → Sites.Id (cascade delete) |
| Title | nvarchar(255) | Required |
| Slug | nvarchar(255) | Required |
| Body | nvarchar(max) | Nullable |
| Metadata | nvarchar(max) | Nullable |
| CreatedAt | datetime2 | Required |
| UpdatedAt | datetime2 | Required |

Unique index on `(SiteId, Slug)`.

### Assets
| Column | Type | Notes |
|---|---|---|
| Id | int | PK, identity |
| SiteId | int | FK → Sites.Id (cascade delete) |
| Filename | nvarchar(255) | Required |
| Url | nvarchar(1000) | Required |
| MimeType | nvarchar(100) | Required |
| Size | bigint | Required |
| AltText | nvarchar(500) | Nullable |
| CreatedAt | datetime2 | Required |
| UpdatedAt | datetime2 | Required |

---

## API Endpoints

### Sites — `/sites`
| Method | Path | Auth |
|---|---|---|
| GET | /sites | No |
| GET | /sites/{id} | No |
| POST | /sites | Yes |
| PUT | /sites/{id} | Yes |
| DELETE | /sites/{id} | Yes |

### Pages — `/pages`
| Method | Path | Auth |
|---|---|---|
| GET | /pages?siteId=&sortBy=&sortDir= | No |
| GET | /pages/{id} | No |
| POST | /pages | Yes |
| PUT | /pages/{id} | Yes |
| DELETE | /pages/{id} | Yes |
| GET | /sites/{siteId}/slug-check?slug=&excludePageId= | No |

### Assets — `/assets`
| Method | Path | Auth |
|---|---|---|
| GET | /assets?siteId=&sortBy=&sortDir= | No |
| GET | /assets/{id} | No |
| POST | /assets (multipart/form-data) | Yes |
| PUT | /assets/{id} (multipart/form-data) | Yes |
| DELETE | /assets/{id} | Yes |

---

## Authentication

`ApiKeyMiddleware` intercepts all requests. Write verbs (POST, PUT, DELETE, PATCH) require an `X-API-Key` header matching the value in `appsettings.json`. GET requests are public. Returns `401 { "error": "Unauthorized" }` on failure.

The key is configured in Swagger via `AddSecurityDefinition` — an **Authorize** button appears in the Swagger UI so you can supply the key before using "Try it out" on write endpoints.

---

## Business Logic

### Slug handling (PageService + SlugHelper)
- On **create**: if no slug is provided, one is auto-generated from the title via `SlugHelper.Generate(title)`.
- If a slug is provided (on create or update), it is normalized via `SlugHelper.Normalize(slug)`: lowercased, spaces/underscores → hyphens, non-alphanumeric stripped, consecutive hyphens collapsed, leading/trailing hyphens trimmed.
- Title changes on update do **not** automatically update the slug.
- `(SiteId, Slug)` uniqueness is checked before save; returns `409 Conflict` on collision.
- The `/slug-check` endpoint returns `{ "available": bool, "normalized": string }`.

### Asset file storage (AssetService)
- Files are saved to `{StorageRootPath}/{siteId}/{filename}` on the local filesystem.
- The public URL stored in the database is `{BaseUrl}/{siteId}/{filename}`.
- On update with a new file: the old file is deleted from disk before saving the new one.
- On delete: the file is removed from disk and the DB record is hard-deleted.

---

## Error Responses

All errors use the shape `{ "error": "descriptive message" }`.

| Scenario | HTTP Status |
|---|---|
| Not found | 404 |
| Invalid/missing API key | 401 |
| Validation error | 400 |
| Slug conflict | 409 |

---

## Key Packages

| Package | Version | Purpose |
|---|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.x | ORM + SQL Server driver |
| Microsoft.EntityFrameworkCore.Tools | 8.0.x | `dotnet ef` CLI migrations |
| Swashbuckle.AspNetCore | 6.9.0 | Swagger/OpenAPI UI |
| AutoMapper | 12.0.1 | Entity ↔ DTO mapping |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | `AddAutoMapper()` DI extension |

> **Note:** EF Core 10+ and Swashbuckle 10+ require .NET 10. Packages are pinned to versions compatible with .NET 8.

---

## Configuration (`appsettings.json`)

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

---

## Running Locally

```bash
# Restore and build
dotnet build

# Apply migrations (creates DB if it doesn't exist)
dotnet ef database update

# Run — API available at http://localhost:5000, https://localhost:5001
dotnet run

# Swagger UI
open https://localhost:5001/swagger
```

> Trust the dev cert once if you haven't already: `dotnet dev-certs https --trust`
