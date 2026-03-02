# Packages

## Installed

| Package | Version | Purpose |
|---|---|---|
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.x | ORM + SQL Server driver |
| Microsoft.EntityFrameworkCore.Tools | 8.0.x | `dotnet ef` CLI |
| Microsoft.EntityFrameworkCore.Design | 8.0.x | Migration scaffolding |
| Swashbuckle.AspNetCore | 6.9.0 | Swagger/OpenAPI UI |
| AutoMapper | 12.0.1 | Entity ↔ DTO mapping |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | `AddAutoMapper()` DI extension |

## Version Constraints

- **EF Core** — pinned to 8.0.x. EF Core 10+ targets net10.0 only and will not install on net8.0.
- **Swashbuckle** — pinned to 6.9.0. Swashbuckle 10+ dropped `Microsoft.OpenApi.Models` and requires net10.0.
- **AutoMapper** — both `AutoMapper` and `AutoMapper.Extensions.Microsoft.DependencyInjection` must be pinned to the same major version (12.0.1). The Extensions package provides `AddAutoMapper(typeof(...))` — do not remove it.

Do not upgrade any of these packages without also updating the target framework.
