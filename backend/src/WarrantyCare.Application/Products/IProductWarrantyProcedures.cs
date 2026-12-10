namespace WarrantyCare.Application.Products;

public interface IProductWarrantyProcedures
{
    Task<ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.ProductModel>>> GetProductModelsAsync();
    Task<ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.WarrantyPolicy>>> GetWarrantyPoliciesAsync(Guid productModelId);
    Task<ProcedureResult<WarrantyCare.Domain.Entities.RegisteredProduct?>> RegisterProductAsync(Guid customerId, RegisterProductRequest request);
}
