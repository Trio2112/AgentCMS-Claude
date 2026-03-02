# API Endpoints

Base URLs: `http://localhost:5000` / `https://localhost:5001`

Auth: write endpoints (POST, PUT, DELETE) require `X-API-Key` header. GETs are public.

All errors return `{ "error": "descriptive message" }`.

| Scenario | Status |
|---|---|
| Not found | 404 |
| Invalid/missing API key | 401 |
| Validation error | 400 |
| Slug conflict | 409 |

## Sites — `/sites`

| Method | Path | Auth |
|---|---|---|
| GET | /sites | No |
| GET | /sites/{id} | No |
| POST | /sites | Yes |
| PUT | /sites/{id} | Yes |
| DELETE | /sites/{id} | Yes |

## Pages — `/pages`

| Method | Path | Auth |
|---|---|---|
| GET | /pages?siteId=&sortBy=&sortDir= | No |
| GET | /pages/{id} | No |
| POST | /pages | Yes |
| PUT | /pages/{id} | Yes |
| DELETE | /pages/{id} | Yes |
| GET | /sites/{siteId}/slug-check?slug=&excludePageId= | No |

Slug behaviour:
- Omit `slug` on POST to auto-generate from title
- Slug is always normalized (lowercase, hyphens, no special chars)
- Title changes do **not** update the slug
- Slug-check returns `{ "available": bool, "normalized": string }`

## Assets — `/assets`

| Method | Path | Auth |
|---|---|---|
| GET | /assets?siteId=&sortBy=&sortDir= | No |
| GET | /assets/{id} | No |
| POST | /assets | Yes |
| PUT | /assets/{id} | Yes |
| DELETE | /assets/{id} | Yes |

POST and PUT use `multipart/form-data`. Files are stored on disk at `{StorageRootPath}/{siteId}/{filename}`. The `Url` field in the response is `{BaseUrl}/{siteId}/{filename}`. DELETE removes both the DB record and the file from disk.
