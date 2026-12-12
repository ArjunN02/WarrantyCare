# WarrantyCare

WarrantyCare is a full-stack product warranty and repair management platform built with React, ASP.NET Core, and PostgreSQL, streamlining product registration, warranty validation, repair requests, and service tracking.

## Features

### Customer

- Create an account and sign in.
- Register products with serial number and purchase date.
- Check warranty coverage and expiration dates.
- Submit repair requests for registered products.
- Track repair status and review status history.
- Accept or decline repair estimates.

### Technician

- View assigned repair jobs.
- Record diagnosis and repair details.
- Submit estimates for out-of-warranty repairs.
- Record parts used and completion summaries.
- Request AI-generated repair suggestions for a work order. Suggestions are for review only and do not update the repair record.

### Manufacturer administrator

- View operational information.
- Manage product models, warranty policies, and service centres.
- Manage technicians and assign them to repair jobs.

## Technology and architecture

- **Frontend:** ReactJS, Vite 6.
- **Backend:** ASP.NET Core Web API on .NET 8.
- **Database:** PostgreSQL.
- **AI suggestions:** Ollama.
- **Containers:** Docker Compose for the frontend and backend.

The backend is organized using Clean Architecture:

```text
backend/
├── src/
│   ├── WarrantyCare.Domain/          # Core entities and business concepts
│   ├── WarrantyCare.Application/     # Use cases, contracts, and validation
│   ├── WarrantyCare.Infrastructure/  # PostgreSQL and Ollama implementations
│   └── WarrantyCare.WebApi/          # HTTP endpoints and application setup
└── database/migrations/               # PostgreSQL schema and procedures

frontend/
└── src/                               # React application and API client
```

Database operations and workflow rules are implemented through PostgreSQL procedures. The C# repositories call those procedures; they do not contain application SQL queries.

## Run locally

### Prerequisites

- .NET 8 SDK
- Node.js and npm
- PostgreSQL
- Ollama, if you want to use local AI suggestions

### 1. Prepare PostgreSQL

Create a PostgreSQL database and run the SQL files in `backend/database/migrations/` in numeric order (`001` through `008`) using pgAdmin or `psql`. Run them once when initializing a new database; do not rerun migrations on a database that already has them applied.

### 2. Configure backend secrets

Create `backend/src/WarrantyCare.WebApi/confidential.json`. This file is ignored by Git. Use your own database values and a signing key of at least 32 characters:

```json
{
  "ConnectionStrings": {
    "WarrantyCare": "Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
  },
  "Auth": {
    "SigningKey": "REPLACE_WITH_A_RANDOM_SECRET_AT_LEAST_32_CHARACTERS"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434/",
    "Model": "qwen3.5:4b"
  }
}
```

For local AI, install Ollama and download the model:

```powershell
ollama pull qwen3.5:4b
```

The backend calls Ollama. The API key or model configuration is not sent to the React app. Ollama Cloud requires cloud usage credits; the local setup above runs the model on your own machine.

### 3. Start the backend

From the project root:

```powershell
cd backend
dotnet run --project .\src\WarrantyCare.WebApi\WarrantyCare.WebApi.csproj --launch-profile http
```

The backend runs at `http://localhost:5068`. In Development, Swagger is available at `http://localhost:5068/swagger`.

### 4. Start the frontend

Open a second terminal from the project root:

```powershell
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`. Vite forwards `/api` requests to the backend at `http://localhost:5068`.

## Run with Docker Compose

Docker Compose starts the React frontend and ASP.NET Core backend. PostgreSQL and Ollama remain services on the host machine; the backend connects to them using `host.docker.internal`.

From the project root, with Docker Desktop, PostgreSQL, and (for AI) Ollama running:

```powershell
docker compose up -d --build
docker compose ps
```

- Frontend: `http://localhost:5173`
- Backend API: `http://localhost:5068`

Stop the containers with:

```powershell
docker compose down
```

## Configuration notes

- `confidential.json` contains local database credentials and the JWT signing key. It is excluded from Git.
- The frontend API base defaults to `/api`, which works with the Vite proxy locally and Nginx in the frontend container.
- For hosted AI, the backend needs a reachable Ollama service and appropriate credentials. Ollama Cloud use is billed according to Ollama's current pricing.
