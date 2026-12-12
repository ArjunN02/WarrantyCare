using Npgsql;
using System.Net.Http.Headers;
using WarrantyCare.Application;
using WarrantyCare.Application.Products;
using WarrantyCare.Infrastructure.Persistence;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Infrastructure.Security;
using WarrantyCare.WebApi.Security;
using WarrantyCare.Application.Repairs;
using WarrantyCare.Application.RepairSuggestions;
using WarrantyCare.Infrastructure.AI;

var builder = WebApplication.CreateBuilder(args);
var confidentialDirectory = File.Exists("/etc/secrets/confidential.json")
    ? "/etc/secrets"
    : builder.Environment.ContentRootPath;
var confidentialConfiguration = new ConfigurationBuilder()
    .SetBasePath(confidentialDirectory)
    .AddJsonFile("confidential.json", optional: false, reloadOnChange: false)
    .Build();
var signingKey = confidentialConfiguration["Auth:SigningKey"];
if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
    throw new InvalidOperationException("Auth:SigningKey must be set to at least 32 characters in confidential.json.");
builder.Configuration.AddConfiguration(confidentialConfiguration);
builder.Services.AddControllers();
builder.Services.AddAuthentication("Bearer").AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, BearerTokenHandler>("Bearer", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddSingleton(new TokenService(signingKey));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(
        "http://localhost:5173",
        "https://warrantycare.nairarjun2002.workers.dev")
        .AllowAnyHeader()
        .AllowAnyMethod()));
builder.Services.AddWarrantyCareApplication();

var connectionString = confidentialConfiguration.GetConnectionString("WarrantyCare")
    ?? throw new InvalidOperationException(
        "Missing ConnectionStrings:WarrantyCare. Add it to the local confidential.json file.");
// In Docker, localhost means this API container; Compose can override only the DB host while credentials stay in confidential.json.
var dockerDatabaseHost = builder.Configuration["Docker:DatabaseHost"];
if (!string.IsNullOrWhiteSpace(dockerDatabaseHost))
{
    var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString)
    {
        Host = dockerDatabaseHost
    };
    connectionString = connectionStringBuilder.ConnectionString;
}
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<CursorProcedureExecutor>();
builder.Services.AddScoped<IProductWarrantyProcedures, ProductWarrantyProcedureRepository>();
builder.Services.AddScoped<IAccountProcedures, AccountProcedureRepository>();
builder.Services.AddScoped<IServiceCentreProcedures, ServiceCentreProcedureRepository>();
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<IRepairProcedures, RepairProcedureRepository>();
builder.Services.AddScoped<IRepairSuggestionProcedures, RepairSuggestionProcedureRepository>();
var ollamaBaseUrl = Environment.GetEnvironmentVariable("OLLAMA_BASE_URL")
    ?? builder.Configuration["Docker:OllamaBaseUrl"]
    ?? confidentialConfiguration["Ollama:BaseUrl"]
    ?? "http://localhost:11434/";
var ollamaUsesCloud = Uri.TryCreate(ollamaBaseUrl, UriKind.Absolute, out var configuredOllamaAddress)
    && configuredOllamaAddress.Host.Equals("ollama.com", StringComparison.OrdinalIgnoreCase);
var ollamaApiKey = Environment.GetEnvironmentVariable("OLLAMA_API_KEY");
if (ollamaUsesCloud && string.IsNullOrWhiteSpace(ollamaApiKey))
    throw new InvalidOperationException("Set the OLLAMA_API_KEY environment variable when using Ollama Cloud.");

var ollamaOptions = new OllamaOptions
{
    BaseUrl = ollamaBaseUrl.TrimEnd('/') + "/",
    Model = Environment.GetEnvironmentVariable("OLLAMA_MODEL")
        ?? (ollamaUsesCloud
            ? "gemma4:31b"
            : confidentialConfiguration["Ollama:Model"] ?? "qwen3.5:4b"),
    ApiKey = ollamaApiKey
};
if (!Uri.TryCreate(ollamaOptions.BaseUrl, UriKind.Absolute, out var ollamaBaseAddress))
    throw new InvalidOperationException("OLLAMA_BASE_URL or Ollama:BaseUrl must be an absolute URL.");
builder.Services.AddSingleton(ollamaOptions);
builder.Services.AddHttpClient<OllamaRepairSuggestionGenerator>(client =>
{
    client.BaseAddress = ollamaBaseAddress;
    client.Timeout = TimeSpan.FromMinutes(2);
    if (!string.IsNullOrWhiteSpace(ollamaOptions.ApiKey))
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ollamaOptions.ApiKey);
});
builder.Services.AddScoped<IRepairSuggestionGenerator>(services => services.GetRequiredService<OllamaRepairSuggestionGenerator>());

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

