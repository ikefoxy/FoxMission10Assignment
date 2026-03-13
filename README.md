# FoxMission10Assignment

Mission #10 for IS 413. This is a React + ASP.NET Core app that reads from `BowlingLeague.sqlite` and displays only Marlins and Sharks bowlers.

## Prerequisites

- .NET SDK 10
- Node.js (includes `npm`)

## Run Locally

1) Start backend API:

```bash
dotnet run --project backend/BowlingLeagueApi.csproj --urls http://localhost:5039
```

2) Start frontend:

```bash
cd frontend
npm install
npm run dev
```

## URLs
- Frontend: `http://localhost:5175` (or the Vite URL shown in terminal)
- API: `http://localhost:5039/api/bowlers`

## Quick Verification

1. Open the API URL and confirm JSON returns.
2. Open the frontend URL and confirm the table loads.
