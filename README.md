# WarrantyCare

WarrantyCare is a React and ASP.NET Core warranty and repair workflow backed by PostgreSQL.

## Troubleshooting guides and Technician Repair AI

Manufacturer admins maintain troubleshooting guides under **Troubleshooting guides** in the admin workspace. Each guide belongs to one product model and can be created, edited, viewed, or deactivated. Only active guides for the exact product model on an assigned repair are passed to the technician copilot.

The technician selects an assigned job and clicks **Generate repair suggestions**. The API checks the Technician role and assignment, loads the repair and active guides through a PostgreSQL stored procedure, then asks the locally running Ollama model for structured suggestions. No prompt box is exposed. Technical causes and checks are returned only when they exactly match statements in the active guides; unsupported model text is filtered out. Suggestions are displayed for review and are never written to the work order.

If there is no active guide for the work order's product model, the API returns the complaint summary, empty cause/check lists, and a message explaining that no technical recommendations were generated.

### Apply the database migration

Run `backend/database/migrations/005_troubleshooting_guides_and_repair_copilot.sql` in pgAdmin Query Tool after migrations `001` through `004`. It creates the guide table and stored procedures, adds status messages, and inserts conservative demo starter guides for `WC-AF-500` and `WC-RF-300`. The demo notes are labelled for admin review; replace them with manufacturer-approved guidance before production use.

### Run Ollama locally on Windows

1. Install Ollama from [ollama.com/download/windows](https://ollama.com/download/windows).
2. In PowerShell, download the configured model:

   ```powershell
   ollama pull qwen2.5:3b
   ```

3. Ensure Ollama is running locally. The default API address is `http://localhost:11434/`.
4. Add these values to the existing, gitignored `backend/src/WarrantyCare.WebApi/confidential.json` alongside the database connection and signing key:

   ```json
   {
     "Ollama": {
       "BaseUrl": "http://localhost:11434/",
       "Model": "qwen2.5:3b"
     }
   }
   ```

   Merge the `Ollama` section into the existing JSON object; do not replace the existing settings. The backend makes requests to Ollama. The React app does not receive the model configuration.

The model runs on the machine hosting the backend. If WarrantyCare is later hosted on another computer, Ollama must run on that host (or on a backend-accessible private machine) and `Ollama:BaseUrl` must point to it.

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
