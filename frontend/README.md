# Plejd Felrapportering – frontend

React-SPA (Vite + TypeScript) som pratar med Plejd-API:t över HTTP med JWT.

## Stack

- **React 19** + **TypeScript**
- **Vite** (dev-server på port `5173`, som API:ts CORS tillåter)
- **react-router-dom** för ruttning och rollbaserade vyer
- Egen CSS (inga UI-bibliotek)

## Kom igång

```bash
cd frontend
npm install
cp .env.example .env     # peka VITE_API_BASE_URL mot API:t (standard http://localhost:5091)
npm run dev
```

Starta API:t separat (se `../backend/README.md`). Logga in med ett demokonto därifrån.

## Skript

| Kommando            | Gör                                        |
| ------------------- | ------------------------------------------ |
| `npm run dev`       | Startar dev-servern (hot reload)           |
| `npm run build`     | Typkollar och bygger produktionsbundle     |
| `npm run typecheck` | Enbart typkontroll (`tsc -b`)              |
| `npm run preview`   | Förhandsvisar en byggd bundle              |

## Struktur

```
src/
  api/        Fetch-klient (JWT), auth-anrop och TypeScript-typer mot API:ts DTO:er
  auth/       AuthContext (token + roll) och useAuth-hook
  routes/     ProtectedRoute (rollskydd) och startväg per roll
  components/ Layout och återanvändbara komponenter
  pages/      Vyer per roll (elektriker / support / kvalitet)
```

Inloggning (US-1.1) och rollbaserad ruttning är på plats. Resterande vyer byggs en i taget.
