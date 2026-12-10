using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Accounts;

public interface IServiceCentreProcedures
{
    Task<ProcedureResult<IReadOnlyList<ServiceCentre>>> GetAllAsync(Guid adminId);
    Task<ProcedureResult<ServiceCentre?>> CreateAsync(Guid adminId, CreateServiceCentreRequest request);
}
