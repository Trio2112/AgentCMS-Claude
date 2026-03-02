# Code Patterns

## Namespace

`AgentCmsClaude.Api` — set explicitly in the csproj. Do not use the default derived from the project filename.

## Layering

Controllers → Services → Repositories. Never skip layers (e.g. no direct DB access in controllers).

## DTOs

Controllers never accept or return entity classes directly. Always use the DTOs in `DTOs/`:
- `*CreateDto` — POST request body
- `*UpdateDto` — PUT request body
- `*ResponseDto` — all responses

## AutoMapper

Mappings are defined in `Mappings/MappingProfile.cs`. Inject `IMapper` into services and call `_mapper.Map<>()` to convert between entities and DTOs. Do not add mappings anywhere else.

## Repository Pattern

Each entity has an interface in `Repositories/Interfaces/` and an EF Core implementation in `Repositories/`. Services depend on interfaces, never concrete implementations.

## Service Return Pattern

Services that can fail (create/update) return a named tuple:
```csharp
Task<(TDto? result, string? error, int statusCode)>
```
Controllers unpack the tuple and call `StatusCode(statusCode, new { error })` on failure.

## Key Files

| File | Purpose |
|---|---|
| `Program.cs` | DI registration and middleware pipeline |
| `appsettings.json` | Connection string, ApiKey, asset storage config |
| `Data/AppDbContext.cs` | EF entity configuration and DbSets |
| `Mappings/MappingProfile.cs` | All AutoMapper mappings |
| `Middleware/ApiKeyMiddleware.cs` | Enforces `X-API-Key` on POST/PUT/DELETE/PATCH |
| `Helpers/SlugHelper.cs` | `Normalize(string)` and `Generate(string)` |
| `Services/AssetService.cs` | File I/O to `StorageRootPath` on disk |
