using Dapper;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed class ProductWarrantyProcedureRepository(CursorProcedureExecutor executor) : IProductWarrantyProcedures
{
    static ProductWarrantyProcedureRepository() => DefaultTypeMap.MatchNamesWithUnderscores = true;

    public async Task<ProcedureResult<IReadOnlyList<ProductModel>>> GetProductModelsAsync()
    {
        var result = await executor.ExecuteAsync<ProductModelRow>("CALL sp_get_product_models(@p_data, @p_status)");
        var models = result.Data.Select(x => ProductModel.Rehydrate(x.Id, x.Name, x.Manufacturer, x.ModelNumber, x.IsActive)).ToArray();
        return new ProcedureResult<IReadOnlyList<ProductModel>>(result.Status.StatusCode, result.Status.Message, models);
    }

    public async Task<ProcedureResult<IReadOnlyList<WarrantyPolicy>>> GetWarrantyPoliciesAsync(Guid productModelId)
    {
        var result = await executor.ExecuteAsync<WarrantyPolicyRow>(
            "CALL sp_get_warranty_policies(@p_product_model_id, @p_data, @p_status)",
            command => command.Parameters.AddWithValue("p_product_model_id", productModelId));
        var policies = result.Data.Select(x => WarrantyPolicy.Rehydrate(x.Id, x.ProductModelId, x.Name, x.DurationInMonths, x.IsActive)).ToArray();
        return new ProcedureResult<IReadOnlyList<WarrantyPolicy>>(result.Status.StatusCode, result.Status.Message, policies);
    }

    public async Task<ProcedureResult<RegisteredProduct?>> RegisterProductAsync(Guid customerId, RegisterProductRequest request)
    {
        var result = await executor.ExecuteAsync<RegisteredProductRow>(
            "CALL sp_register_product(@p_customer_id, @p_product_model_id, @p_warranty_policy_id, @p_serial_number, @p_purchase_date, @p_data, @p_status)",
            command =>
            {
                command.Parameters.AddWithValue("p_customer_id", customerId);
                command.Parameters.AddWithValue("p_product_model_id", request.ProductModelId);
                command.Parameters.AddWithValue("p_warranty_policy_id", request.WarrantyPolicyId);
                command.Parameters.AddWithValue("p_serial_number", request.SerialNumber.Trim());
                command.Parameters.AddWithValue("p_purchase_date", request.PurchaseDate);
            });
        var row = result.Data.SingleOrDefault();
        var product = row is null ? null : RegisteredProduct.Rehydrate(row.Id, row.CustomerId, row.ProductModelId, row.WarrantyPolicyId, row.SerialNumber, row.PurchaseDate);
        return new ProcedureResult<RegisteredProduct?>(result.Status.StatusCode, result.Status.Message, product);
    }

    public async Task<ProcedureResult<IReadOnlyList<CustomerProduct>>> GetCustomerProductsAsync(Guid customerId)
    {
        var result = await executor.ExecuteAsync<CustomerProductRow>("CALL sp_get_customer_products(@p_customer_id, @p_data, @p_status)",
            command => command.Parameters.AddWithValue("p_customer_id", customerId));
        var products = result.Data.Select(x => new CustomerProduct(x.Id, x.ProductModelId, x.ProductName, x.Manufacturer,
            x.ModelNumber, x.SerialNumber, x.PurchaseDate, x.WarrantyEndDate, x.IsUnderWarranty)).ToArray();
        return new(result.Status.StatusCode, result.Status.Message, products);
    }

    public async Task<ProcedureResult<ProductModel?>> CreateProductModelAsync(Guid adminId, CreateProductModelRequest request)
    {
        var result = await executor.ExecuteAsync<ProductModelRow>("CALL sp_create_product_model(@p_admin_id,@p_name,@p_manufacturer,@p_model_number,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_admin_id", adminId); c.Parameters.AddWithValue("p_name", request.Name.Trim()); c.Parameters.AddWithValue("p_manufacturer", request.Manufacturer.Trim()); c.Parameters.AddWithValue("p_model_number", request.ModelNumber.Trim()); });
        var row = result.Data.SingleOrDefault();
        var model = row is null ? null : ProductModel.Rehydrate(row.Id, row.Name, row.Manufacturer, row.ModelNumber, row.IsActive);
        return new(result.Status.StatusCode, result.Status.Message, model);
    }

    public async Task<ProcedureResult<WarrantyPolicy?>> CreateWarrantyPolicyAsync(Guid adminId, CreateWarrantyPolicyRequest request)
    {
        var result = await executor.ExecuteAsync<WarrantyPolicyRow>("CALL sp_create_warranty_policy(@p_admin_id,@p_product_model_id,@p_name,@p_duration_in_months,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_admin_id", adminId); c.Parameters.AddWithValue("p_product_model_id", request.ProductModelId); c.Parameters.AddWithValue("p_name", request.Name.Trim()); c.Parameters.AddWithValue("p_duration_in_months", request.DurationInMonths); });
        var row = result.Data.SingleOrDefault();
        var policy = row is null ? null : WarrantyPolicy.Rehydrate(row.Id, row.ProductModelId, row.Name, row.DurationInMonths, row.IsActive);
        return new(result.Status.StatusCode, result.Status.Message, policy);
    }

    private sealed record ProductModelRow(Guid Id, string Name, string Manufacturer, string ModelNumber, bool IsActive);
    private sealed record WarrantyPolicyRow(Guid Id, Guid ProductModelId, string Name, int DurationInMonths, bool IsActive);
    private sealed record RegisteredProductRow(Guid Id, Guid CustomerId, Guid ProductModelId, Guid WarrantyPolicyId, string SerialNumber, DateOnly PurchaseDate);
    private sealed record CustomerProductRow(Guid Id, Guid ProductModelId, string ProductName, string Manufacturer, string ModelNumber,
        string SerialNumber, DateOnly PurchaseDate, DateOnly WarrantyEndDate, bool IsUnderWarranty);
}
