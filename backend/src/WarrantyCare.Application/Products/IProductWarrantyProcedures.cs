namespace WarrantyCare.Application.Products;

public interface IProductWarrantyProcedures
{
    Task<ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.ProductModel>>> GetProductModelsAsync();
    Task<ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.WarrantyPolicy>>> GetWarrantyPoliciesAsync(Guid productModelId);
    Task<ProcedureResult<WarrantyCare.Domain.Entities.RegisteredProduct?>> RegisterProductAsync(Guid customerId, RegisterProductRequest request);
    Task<ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.CustomerProduct>>> GetCustomerProductsAsync(Guid customerId);
    Task<ProcedureResult<WarrantyCare.Domain.Entities.ProductModel?>> CreateProductModelAsync(Guid adminId, CreateProductModelRequest request);
    Task<ProcedureResult<WarrantyCare.Domain.Entities.WarrantyPolicy?>> CreateWarrantyPolicyAsync(Guid adminId, CreateWarrantyPolicyRequest request);
}
