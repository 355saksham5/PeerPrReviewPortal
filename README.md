# Peer PR Review Portal

A team portal for tracking open pull requests, auto-assigning reviewers, and measuring review activity across repositories.

## Problem

- Hard to track which PRs still need review
- Review load concentrates on a few people
- No visibility into who is reviewing what

## Solution

- Central list of PRs awaiting review
- Automatic reviewer assignment using group-based rules and least-recently-used (LRU) logic
- Leaderboard of review activity
- GitHub OAuth sign-in

## Repository layout

```
PeerPrReviewPortal/
├── ReviewPortalApi/          # ASP.NET Core 8 Web API
│   ├── ReviewPortalApi/      # Main API (SQL Server + MongoDB scaffold)
│   └── TestMongo/            # Lightweight MongoDB connectivity harness
└── ReviewPortalUI/           # Angular 19 SPA
```

## Architecture

```mermaid
flowchart LR
    UI[ReviewPortalUI\nAngular 19] -->|HTTPS + JWT| API[ReviewPortalApi\nASP.NET Core 8]
    API --> SQL[(SQL Server\nApiDbContext)]
    API --> Mongo[(MongoDB\nMongoDbContext)]
    API --> GitHub[GitHub OAuth / API]
```

| Layer | Responsibility |
|-------|----------------|
| **Controllers** | HTTP endpoints, auth, request validation |
| **Business (Bal)** | Reviewer assignment, status rules, view-model mapping |
| **Repository** | EF Core data access (`ApiDbContext`) |
| **Models** | Domain entities, DTOs, Mongo document models (`*Mg`) |

### Reviewer assignment (MVP)

When a PR is submitted:

1. Repository name is parsed from the GitHub URL.
2. Matching review **groups** are loaded (falls back to a `default` group).
3. One optimal reviewer is picked per group (lowest `TotalReviews`, then oldest `LastAssigned`).
4. The author is excluded from assignment.

Repository-specific rules (e.g. `businessruleapi`) can extend group selection in `PullRequestBal`.

## Technology stack

| Component | Technology |
|-----------|------------|
| API | ASP.NET Core 8, EF Core, Refit |
| UI | Angular 19, Angular Material |
| Primary database | SQL Server (LocalDB in dev) |
| MongoDB (in progress) | MongoDB.EntityFrameworkCore 8.x |
| Auth | GitHub OAuth → JWT |
| API docs | Swagger (Development) |

> **Note:** Repositories currently use `ApiDbContext` (SQL Server). `MongoDbContext` and the `TestMongo` project are wired for the ongoing MongoDB migration; document models live under `Models/MongoDbModels/`.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/) and npm
- SQL Server or LocalDB
- [MongoDB](https://www.mongodb.com/try/download/community) (optional; for Mongo experiments)
- GitHub OAuth app (Client ID + Secret)

## Configuration

### API — `ReviewPortalApi/ReviewPortalApi/appsettings.json`

| Section | Purpose |
|---------|---------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `MongoDb` | MongoDB connection string and database name |
| `GithubAppClientSettings` | OAuth app credentials |
| `GithubApiClientSettings` | GitHub REST API base URL |
| `Jwt` | Token issuer, audience, and signing secret |

Use [User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) or environment variables for credentials in local development:

```bash
cd ReviewPortalApi/ReviewPortalApi
dotnet user-secrets set "GithubAppClientSettings:ClientId" "<your-client-id>"
dotnet user-secrets set "GithubAppClientSettings:ClientSecret" "<your-client-secret>"
dotnet user-secrets set "Jwt:Secret" "<your-jwt-secret>"
```

### UI — GitHub OAuth callback

Register `https://localhost:4200/callback` as the authorization callback URL in your GitHub OAuth app. Client settings are in `ReviewPortalUI/src/app/core/auth/auth.config.ts`.

## Running locally

### 1. Database

Ensure SQL Server LocalDB (or your configured server) is running. Create/update the schema with EF Core migrations when available, or apply your team's existing migration process.

For MongoDB experiments:

```bash
# default connection: mongodb://localhost:27017, database: reviewportaldb
mongod
```

### 2. API

```bash
cd ReviewPortalApi/ReviewPortalApi
dotnet run --launch-profile https
```

Swagger: `https://localhost:7063/swagger`

### 3. UI

```bash
cd ReviewPortalUI
npm install
npm start
```

App: `https://localhost:4200`

### 4. MongoDB harness (optional)

```bash
cd ReviewPortalApi/TestMongo
dotnet run
```

Health check: `GET /api/mongohealth`

Docker:

```bash
cd ReviewPortalApi
docker build -f TestMongo/Dockerfile -t reviewportal-testmongo .
docker run -p 8080:8080 -e MongoDb__ConnectionString=mongodb://host.docker.internal:27017 reviewportal-testmongo
```

## API overview

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/auth/login` | Exchange GitHub auth code for JWT |
| `GET` | `/api/user` | Current user profile |
| `GET` | `/api/user/assigned-pull-requests` | PRs assigned to current user |
| `GET` | `/api/user/my-pull-requests` | PRs opened by current user |
| `GET` | `/api/user/leaderboard` | Reviewers ranked by total reviews |
| `PUT` | `/api/user/status` | Update current user's reviewer status |
| `GET` | `/api/pullrequests` | All open PRs |
| `POST` | `/api/pullrequests` | Submit a new PR for review |
| `PUT` | `/api/pullrequests/{id}/status` | Approve / request changes |
| `PUT` | `/api/pullrequests/{id}/reviewers` | Reassign reviewers (admin) |
| `GET/POST/PUT` | `/api/groups`, `/api/repositories` | Group and repo configuration |

Admin routes under `/api/users` require the `Admin` role.

## MVP checklist

- [x] Users add a PR they opened
- [x] Maintained list of PRs needing review
- [x] Auto-assign reviewers (2 via group rules; configurable per repo)
- [x] LRU-style distribution using review counts and last-assigned date
- [x] Leaderboard of review counts
- [ ] Pick up stale PRs after X days (planned)
- [ ] Full MongoDB migration (in progress)

## Security

| Area | Practice |
|------|----------|
| **JWT** | Minimum 32-character secret required at startup; use User Secrets in dev (`appsettings.Development.json` provides a dev-only default). |
| **Authorization** | `AddAuthorization()` registered; Admin-only routes use `[Authorize(Roles = "Admin")]`. Reviewer reassignment is Admin-only. |
| **Claims** | Controllers use `TryGetUserId()` — missing/invalid claims return `401`, not user ID `0`. |
| **OAuth** | UI validates `state` parameter to mitigate CSRF on GitHub callback. |
| **Input** | DTOs use `[Required]` / `[Url]`; GitHub URLs validated server-side via `Uri.TryCreate` with exact host check. |
| **Secrets** | GitHub client ID/secret and JWT values belong in User Secrets or environment variables — never commit real credentials. |
| **UI links** | External GitHub URLs are allowlisted (`https://github.com` only) before binding to `[href]`; `rel="noopener noreferrer"` on new tabs. |

**Known limitation:** JWT is stored in `localStorage` (SPA default). For production hardening, consider HttpOnly cookies issued by the API.

## Development notes

- CORS allows `http(s)://localhost:4200` and supports `DELETE` for admin endpoints.
- UI config lives in `ReviewPortalUI/src/environments/` (development file swapped via `angular.json`).
- Naming: `Bal` = business access layer; `Mg` suffix = MongoDB document models.

## License

Internal / team use — see repository maintainers for distribution terms.
