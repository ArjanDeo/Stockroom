# Stockroom

Inventory management for individuals and small businesses.

## Architecture

```
┌──────────────────┐   /api (Vite proxy)   ┌──────────────────┐        ┌──────────────┐
│ stockroom-svelte │ ────────────────────▶ │  Stockroom.API   │ ─────▶ │ stockroom.db │
│ SvelteKit + TW   │ ◀──────────────────── │ ASP.NET Identity │        │   (SQLite)   │
└──────────────────┘   Identity cookie     └──────────────────┘        └──────────────┘
```

- **Stockroom.API** — controllers, `Program.cs`, ASP.NET Core Identity API endpoints under `/api/auth`.
- **Stockroom.DataAccess** — `StockroomDbContext` (Identity tables), migrations, models, exceptions.
- **stockroom-svelte** — SvelteKit + TypeScript + Tailwind frontend.

## Getting Started

### Prerequisites
- .NET 10 SDK
- Node.js 22+

### Backend
```bash
cd src/Stockroom.API
dotnet run
```
Runs on http://localhost:5258. The SQLite file `stockroom.db` is created next to the API project on first run and migrations are applied automatically. `Stockroom.API.http` has register / login / me / logout requests to try.

### Frontend
```bash
cd src/stockroom-svelte
npm install
npm run dev
```
Runs on http://localhost:5173. Requests to `/api` are proxied to the backend so the Identity cookie stays same-origin.

### Adding a migration
```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> -p src/Stockroom.DataAccess -s src/Stockroom.API -o Migrations
```

## Roadmap
- [ ] Sign-in and register pages
- [ ] Items and variants
- [ ] Stock tracking and low-stock alerts
- [ ] CSV import / export
