using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WarrantyCare.Application.Products;

namespace WarrantyCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddWarrantyCareApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterProductRequestValidator>();
        services.AddScoped<ProductWarrantyService>();
        return services;
    }
}

