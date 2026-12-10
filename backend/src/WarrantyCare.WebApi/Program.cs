using Npgsql;
using WarrantyCare.Application;
using WarrantyCare.Application.Products;
using WarrantyCare.Infrastructure.Persistence;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Infrastructure.Security;
using WarrantyCare.WebApi.Security;
using WarrantyCare.Application.Repairs;

var builder = WebApplication.CreateBuilder(args);
var confidentialConfiguration = new ConfigurationBuilder()
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("confidential.json", optional: false, reloadOnChange: false)
    .Build();
var signingKey = confidentialConfiguration["Auth:SigningKey"];
if (string.IsNullOrWhiteSpace(signingKey) || signingKey.Length < 32)
    throw new InvalidOperationException("Auth:SigningKey must be set to at least 32 characters in confidential.json.");
builder.Services.AddControllers();
builder.Services.AddAuthentication("Bearer").AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, BearerTokenHandler>("Bearer", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddSingleton(new TokenService(signingKey));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddWarrantyCareApplication();

var connectionString = confidentialConfiguration.GetConnectionString("WarrantyCare")
    ?? throw new InvalidOperationException(
        "Missing ConnectionStrings:WarrantyCare. Add it to the local confidential.json file.");
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<CursorProcedureExecutor>();
builder.Services.AddScoped<IProductWarrantyProcedures, ProductWarrantyProcedureRepository>();
builder.Services.AddScoped<IAccountProcedures, AccountProcedureRepository>();
builder.Services.AddScoped<IServiceCentreProcedures, ServiceCentreProcedureRepository>();
builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
builder.Services.AddScoped<IRepairProcedures, RepairProcedureRepository>();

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

