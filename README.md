# WarrantyCare

WarrantyCare is a React and ASP.NET Core warranty and repair workflow backed by PostgreSQL.

## Technician Repair Copilot

A technician selects an assigned job and clicks **Generate repair suggestions**. The API verifies the Technician role and assignment, loads repair details through the existing PostgreSQL stored procedure, and sends the product name, manufacturer, model, issue category, and customer complaint to Ollama. Ollama returns a structured issue summary, possible causes, and diagnostic checks. Suggestions are for technician review and are never saved to the work order.

### Use Ollama Cloud on Render

The deployed backend can call Ollama Cloud directly, so Ollama does not need to run on your PC. In the Render dashboard, open the WarrantyCare backend service's **Environment** settings and add:

| Variable | Value |
| --- | --- |
| `OLLAMA_BASE_URL` | `https://ollama.com/` |
| `OLLAMA_MODEL` | `gemma4:31b` |
| `OLLAMA_API_KEY` | Your key from [Ollama API keys](https://ollama.com/settings/keys) |

Keep the API key in Render's environment settings. Do not put it in React code or commit it to GitHub. The backend sends it to Ollama as a Bearer token. Restart/redeploy the backend after adding the variables. Repair product details and customer complaint text are sent to Ollama Cloud to generate suggestions. Cloud inference is billed per token; see [Ollama pricing](https://ollama.com/pricing).

### Run Ollama locally for development

Local development still uses Ollama at `http://localhost:11434/` by default. Install Ollama from [ollama.com/download/windows](https://ollama.com/download/windows), then download the local model:

```powershell
ollama pull qwen3.5:4b
```

For local overrides, set `OLLAMA_BASE_URL` and `OLLAMA_MODEL` in the backend process environment. The React app never receives the Ollama URL or API key.

## Run the project

Start the backend:

```powershell
cd D:\Full_Stack_Projects\WARRANTYCARE\backend
dotnet run --project .\src\WarrantyCare.WebApi\WarrantyCare.WebApi.csproj
```

Start the frontend in a second PowerShell window:

```powershell
cd D:\Full_Stack_Projects\WARRANTYCARE\frontend
npm run dev
```

Run backend tests:

```powershell
cd D:\Full_Stack_Projects\WARRANTYCARE\backend
dotnet test .\WarrantyCare.sln
```
