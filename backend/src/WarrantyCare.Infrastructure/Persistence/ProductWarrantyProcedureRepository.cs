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

    private sealed record ProductModelRow(Guid Id, string Name, string Manufacturer, string ModelNumber, bool IsActive);
    private sealed record WarrantyPolicyRow(Guid Id, Guid ProductModelId, string Name, int DurationInMonths, bool IsActive);
    private sealed record RegisteredProductRow(Guid Id, Guid CustomerId, Guid ProductModelId, Guid WarrantyPolicyId, string SerialNumber, DateOnly PurchaseDate);
}
