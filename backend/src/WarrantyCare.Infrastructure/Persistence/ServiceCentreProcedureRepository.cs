using WarrantyCare.Application.Accounts;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed class ServiceCentreProcedureRepository(CursorProcedureExecutor executor) : IServiceCentreProcedures
{
    public async Task<ProcedureResult<IReadOnlyList<ServiceCentre>>> GetAllAsync(Guid adminId)
    {
        var result = await executor.ExecuteAsync<ServiceCentreRow>("CALL sp_get_service_centres(@p_admin_id,@p_data,@p_status)", c => c.Parameters.AddWithValue("p_admin_id", adminId));
        return new(result.Status.StatusCode, result.Status.Message, result.Data.Select(x => new ServiceCentre(x.Id, x.Name, x.Address, x.IsActive)).ToArray());
    }

    public async Task<ProcedureResult<ServiceCentre?>> CreateAsync(Guid adminId, CreateServiceCentreRequest request)
    {
        var result = await executor.ExecuteAsync<ServiceCentreRow>("CALL sp_create_service_centre(@p_admin_id,@p_name,@p_address,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_admin_id", adminId); c.Parameters.AddWithValue("p_name", request.Name.Trim()); c.Parameters.AddWithValue("p_address", request.Address.Trim()); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new ServiceCentre(row.Id, row.Name, row.Address, row.IsActive));
    }

    private sealed record ServiceCentreRow(Guid Id, string Name, string Address, bool IsActive);
}
