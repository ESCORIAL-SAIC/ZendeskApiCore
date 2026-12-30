# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core 8 Web API (single project, `ZendeskApiCore/`) that exposes Escorial's web/Zendesk complaint data ("reclamos web") to Zendesk integrations. It reads and writes an existing PostgreSQL database (`ESCORIALContext`, connection string `EscorialPostgreSql`). Code, comments, XML docs and API messages are in Spanish.

## Commands

```bash
dotnet build ZendeskApiCore.sln
dotnet run --project ZendeskApiCore          # http://localhost:5294 (https profile: https://localhost:7159)
dotnet tool restore                          # restores dotnet-ef 8.0.6 from ZendeskApiCore/.config
```

Swagger UI is served at `/swagger` in all environments. No linter configured. Tests: `dotnet test ZendeskApiCore.sln` (xUnit project `ZendeskApiCore.Tests/`, unit tests like `AdjuntoValidador`, plus controller tests for adjuntos and ProblemaGeneral on in-memory SQLite; never touch the real DB). `ZendeskApiCore/ZendeskApiCore.http` is a stale template and doesn't reflect the real endpoints.

## CI/CD

GitHub Actions; branches `dev` (release candidates) and `main` (stable). Merge commits only.

- `tests.yml` (check `test`) runs the tests on every PR to `dev`/`main`.
- `build-pr.yml` (check `Compilar API`) publishes the PR's code with its final version into `zendesk-api-core-<version>.zip`. PRs to `dev` must be up to date with it.
- `publicar.yml`, on merge, releases that same zip without rebuilding: `X.Y.Z-rc.N` for `dev`, `X.Y.Z` for the `dev` → `main` PR. **Every merge to `dev` publishes an rc.**
- The version lives in annotated tags (`versionCode=N`), never in the csproj. PR label sets the bump: `bugfix` (default), `feature`, `breaking`.
- Job `desplegar` (in `publicar.yml`) installs stable releases only, on a self-hosted runner on the IIS server (label `iis-zendesk-api`, exclusive to this job). The deploy script lives on the server, not here. It relies on anonymous `GET /version` and `GET /health/ready` (200 if the DB is reachable, else 503). Run pending `sql/` scripts before merging to `main`: the health check does not detect missing tables.
- The self-hosted runner has a pre-job filter on the server that rejects anything except `publicar.yml` from `main`. Renaming that workflow or changing its trigger requires updating the filter first.
- `claude.yml` runs the Claude agent on GitHub-hosted runners, only for `maurinicolas`: `@claude` in an issue or PR conversation, or a review with "Request changes". It opens PRs to `dev`; it never approves or merges.
- The repo is public, so release zips are too: never commit real settings; only the placeholder `appsettings.json` ships.

## Architecture

- **No service/repository layer.** Controllers (`Controllers/`) inject `ESCORIALContext`, `IMapper` and `ILogger` via primary constructors and query EF Core directly, mostly with LINQ query syntax and left joins (`join ... into x from y in x.DefaultIfEmpty()`) that project into DTOs.
- **Controller conventions** (follow when adding endpoints): `[Route("api/[controller]")]`, `[Authorize(Policy = "RequireUserRole" | "RequireAdministratorRole")]`, each action wrapped in try/catch that logs and returns `StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.")`, empty results return `NotFound()`, invalid ids (`Guid.Empty`) return `BadRequest`. Every action has full `///` XML docs with `<response code>` entries — the XML doc file is generated (`GenerateDocumentationFile`) and loaded by Swagger, so it must exist at build output.
- **Data model is database-first** via EF Core Power Tools (`efpt.config.json`), not migrations. Many entities are mapped to PostgreSQL **views** in the `web` schema (`api_login`, `api_zendeskreclamosweb_*`) via `ToView(...)`, so they are read-only; writable tables are `web.reclamowebzendesk` / `web.items_reclamowebzendesk`. The generated models and `ESCORIALContext` have since been hand-edited (renamed properties with `[Column]` attributes, extra DbSets/entities like `TrReclamo`, `Flag`, `Rubro`, `Etiqueta`), so **do not re-run the scaffolder over them** — edit by hand.
- **Schema changes**: additive SQL scripts in `sql/` (numbered `NNN-*.sql`), run by hand against the DB; then edit models/`ESCORIALContext` by hand. `004-problemageneral-problema.sql` creates `web.problemageneral_problema` (general problem ↔ Calipso internal problem mapping), loaded and used by Calipso only; the API neither reads nor writes it, so it has no model.
- **Problemas generales**: `GET api/ProblemaGeneral[/{id}]` reads table `web.problemageneral` (9 fixed rows). `ItemReclamoWebZendesk.ProblemaGeneralId` (`problemageneral_id`, nullable) stores the client's choice; `ProblemaId` (`problema`) is still the internal fault.
- **Adjuntos**: `POST api/ReclamoWebZendesk/{id}/adjunto` (multipart, field `archivo`), `GET .../{id}/adjuntos`, `GET .../{id}/adjunto/{adjuntoId}`. Metadata in `web.adjuntoreclamo`, files on disk under config `Adjuntos:Ruta` named `guid.ext`. Rules in `AdjuntoValidador` (10 MB, 5 per reclamo, jpg/png/pdf + magic bytes). All storage I/O goes through `AccederArchivoAdjuntoAsync` (swap point for Graph). Server is IIS on Windows; `Adjuntos:Ruta` is temporarily `C:\Escorial\Adjuntos`, which must be outside the site directory and grant the application pool identity read/write permission.
- **DTOs** live alongside entities in `Models/` (`*Dto.cs`). AutoMapper maps are all in `MappingProfile.cs`; many controllers also project to DTOs manually in LINQ instead.
- **Auth** (`Program.cs`, `LoginController`): `POST api/Login` validates user/password against the `web.api_login` view and issues a 24h HS256 JWT (config `JWT:ClaveSecreta`, `JWT:Issuer`, `JWT:Audience`) carrying the user's role as a claim. Roles are string literals like `"1 - Administrador"`, `"2 - Usuario"`, `"3 - Usuario Zendesk"`, `"4 - Administrador Zendesk"`, referenced by the two authorization policies. A configured master token (`JWT:VivaPeron`) sent as a Bearer token bypasses JWT validation and grants all roles.
- **Logging**: Serilog to console and `logs/app.log` (daily rolling).
- `appsettings.json` in the repo holds placeholders; real values come from `appsettings.{Environment}.json`.
