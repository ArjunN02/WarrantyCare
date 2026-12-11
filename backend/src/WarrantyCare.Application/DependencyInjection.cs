using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WarrantyCare.Application.Products;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Application.Repairs;
using WarrantyCare.Application.FluentValidation;
using WarrantyCare.Application.RepairSuggestions;

namespace WarrantyCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddWarrantyCareApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterProductRequestValidator>();
        services.AddScoped<ProductWarrantyService>();
        services.AddScoped<AccountService>();
        services.AddScoped<RepairService>();
        services.AddScoped<RepairSuggestionService>();
        return services;
    }
}

