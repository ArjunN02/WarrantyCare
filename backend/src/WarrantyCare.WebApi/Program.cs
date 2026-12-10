using Npgsql;
using WarrantyCare.Application;
using WarrantyCare.Application.Products;
using WarrantyCare.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile(Path.Combine(builder.Environment.ContentRootPath, "confidential.json"), optional: true, reloadOnChange: true);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddWarrantyCareApplication();

var connectionString = builder.Configuration.GetConnectionString("WarrantyCare")
    ?? throw new InvalidOperationException(
        "Missing ConnectionStrings:WarrantyCare. Add it to the local confidential.json file.");
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddScoped<CursorProcedureExecutor>();
builder.Services.AddScoped<IProductWarrantyProcedures, ProductWarrantyProcedureRepository>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("Frontend");
app.MapControllers();
app.Run();

