using Dapper;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Infrastructure.Persistence;

public sealed class AccountProcedureRepository(CursorProcedureExecutor executor) : IAccountProcedures
{
    public async Task<ProcedureResult<UserAccount?>> GetByEmailAsync(string email)
    {
        var result = await executor.ExecuteAsync<AccountRow>("CALL sp_get_user_by_email(@p_email, @p_data, @p_status)",
            command => command.Parameters.AddWithValue("p_email", email));
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : Map(row));
    }

    public async Task<ProcedureResult<UserAccount?>> RegisterCustomerAsync(string email, string displayName, string passwordHash)
    {
        var result = await executor.ExecuteAsync<AccountRow>("CALL sp_register_customer(@p_email, @p_display_name, @p_password_hash, @p_data, @p_status)", command =>
        {
            command.Parameters.AddWithValue("p_email", email);
            command.Parameters.AddWithValue("p_display_name", displayName);
            command.Parameters.AddWithValue("p_password_hash", passwordHash);
        });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : Map(row));
    }

    public async Task<ProcedureResult<UserAccount?>> BootstrapAdminAsync(string email, string displayName, string passwordHash)
    {
        var result = await executor.ExecuteAsync<AccountRow>("CALL sp_bootstrap_admin(@p_email,@p_display_name,@p_password_hash,@p_data,@p_status)", command =>
        { command.Parameters.AddWithValue("p_email", email); command.Parameters.AddWithValue("p_display_name", displayName); command.Parameters.AddWithValue("p_password_hash", passwordHash); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : Map(row));
    }

    public async Task<ProcedureResult<UserAccount?>> RegisterTechnicianAsync(Guid adminId, Guid serviceCentreId, string email, string displayName, string passwordHash)
    {
        var result = await executor.ExecuteAsync<StaffRow>("CALL sp_register_technician(@p_admin_id,@p_service_centre_id,@p_email,@p_display_name,@p_password_hash,@p_data,@p_status)", c =>
        { c.Parameters.AddWithValue("p_admin_id", adminId); c.Parameters.AddWithValue("p_service_centre_id", serviceCentreId); c.Parameters.AddWithValue("p_email", email); c.Parameters.AddWithValue("p_display_name", displayName); c.Parameters.AddWithValue("p_password_hash", passwordHash); });
        var row = result.Data.SingleOrDefault();
        return new(result.Status.StatusCode, result.Status.Message, row is null ? null : new UserAccount(row.Id, row.Email, row.DisplayName, "", row.Role, true));
    }

    public async Task<ProcedureResult<IReadOnlyList<TechnicianAccount>>> GetTechniciansAsync(Guid adminId)
    {
        var result = await executor.ExecuteAsync<TechnicianRow>("CALL sp_get_active_technicians(@p_admin_id,@p_data,@p_status)", c => c.Parameters.AddWithValue("p_admin_id", adminId));
        var data = result.Data.Select(x => new TechnicianAccount(x.Id, x.DisplayName, x.Email, x.ServiceCentreId)).ToArray();
        return new(result.Status.StatusCode, result.Status.Message, data);
    }

    private static UserAccount Map(AccountRow row) => new(row.Id, row.Email, row.DisplayName, row.PasswordHash ?? "", row.Role, row.IsActive);
    private sealed record AccountRow(Guid Id, string Email, string DisplayName, string? PasswordHash, string Role, bool IsActive);
    private sealed record StaffRow(Guid Id, string Email, string DisplayName, string Role, Guid ServiceCentreId);
    private sealed record TechnicianRow(Guid Id, string DisplayName, string Email, Guid ServiceCentreId);
}
