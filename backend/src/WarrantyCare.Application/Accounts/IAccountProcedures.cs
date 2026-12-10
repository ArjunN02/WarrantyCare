namespace WarrantyCare.Application.Accounts;

public interface IAccountProcedures
{
    Task<Products.ProcedureResult<WarrantyCare.Domain.Entities.UserAccount?>> GetByEmailAsync(string email);
    Task<Products.ProcedureResult<WarrantyCare.Domain.Entities.UserAccount?>> RegisterCustomerAsync(string email, string displayName, string passwordHash);
    Task<Products.ProcedureResult<WarrantyCare.Domain.Entities.UserAccount?>> BootstrapAdminAsync(string email, string displayName, string passwordHash);
    Task<Products.ProcedureResult<WarrantyCare.Domain.Entities.UserAccount?>> RegisterTechnicianAsync(Guid adminId, Guid serviceCentreId, string email, string displayName, string passwordHash);
    Task<Products.ProcedureResult<IReadOnlyList<WarrantyCare.Domain.Entities.TechnicianAccount>>> GetTechniciansAsync(Guid adminId);
}
