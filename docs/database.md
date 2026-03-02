# Database Architecture

SQL Server Express — instance `.\SQLEXPRESS`, database `AgentCMSClaude`.

## Sites

| Column | Type | Notes |
|---|---|---|
| Id | int | PK, identity |
| Name | nvarchar(255) | Required |
| Domain | nvarchar(255) | Required |
| Description | nvarchar(max) | Nullable |
| CreatedAt | datetime2 | Required |
| UpdatedAt | datetime2 | Required |

## Pages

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

## Assets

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

## Migrations

Managed via EF Core. Migration files live in `agentcms-claude.api/Data/Migrations/`.

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```
