using Mapster;
using WarrantyCare.Application.Products;
using WarrantyCare.Domain.Entities;

namespace WarrantyCare.Application.Accounts;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public sealed class AccountService(IAccountProcedures procedures, IServiceCentreProcedures serviceCentreProcedures, IPasswordHasher passwordHasher)
{
    public bool VerifyPassword(string password, string hash) => passwordHasher.Verify(password, hash);
    public async Task<ProcedureResult<AccountDto>> RegisterCustomerAsync(RegisterCustomerRequest request)
    {
        var result = await procedures.RegisterCustomerAsync(request.Email.Trim(), request.DisplayName.Trim(), passwordHasher.Hash(request.Password));
        return new(result.StatusCode, result.Message, result.Data?.Adapt<AccountDto>());
    }

    public async Task<ProcedureResult<AccountDto>> BootstrapAdminAsync(BootstrapAdminRequest request)
    {
        var result = await procedures.BootstrapAdminAsync(request.Email.Trim(), request.DisplayName.Trim(), passwordHasher.Hash(request.Password));
        return new(result.StatusCode, result.Message, result.Data?.Adapt<AccountDto>());
    }

    public async Task<ProcedureResult<AccountDto>> RegisterTechnicianAsync(Guid adminId, RegisterTechnicianRequest request)
    {
        var result = await procedures.RegisterTechnicianAsync(adminId, request.ServiceCentreId, request.Email.Trim(), request.DisplayName.Trim(), passwordHasher.Hash(request.Password));
        return new(result.StatusCode, result.Message, result.Data?.Adapt<AccountDto>());
    }

    public async Task<ProcedureResult<IReadOnlyList<TechnicianDto>>> GetTechniciansAsync(Guid adminId)
    {
        var result = await procedures.GetTechniciansAsync(adminId);
        return new(result.StatusCode, result.Message, (result.Data ?? Array.Empty<TechnicianAccount>()).Adapt<TechnicianDto[]>());
    }

    public async Task<ProcedureResult<IReadOnlyList<ServiceCentreDto>>> GetServiceCentresAsync(Guid adminId)
    {
        var result = await serviceCentreProcedures.GetAllAsync(adminId);
        return new(result.StatusCode, result.Message, (result.Data ?? Array.Empty<ServiceCentre>()).Adapt<ServiceCentreDto[]>());
    }

    public async Task<ProcedureResult<ServiceCentreDto?>> CreateServiceCentreAsync(Guid adminId, CreateServiceCentreRequest request)
    {
        var result = await serviceCentreProcedures.CreateAsync(adminId, request);
        var dto = result.Data?.Adapt<ServiceCentreDto>();
        return new(result.StatusCode, result.Message, dto);
    }

    public async Task<(ProcedureResult<AccountDto> Result, string? PasswordHash)> GetForLoginAsync(string email)
    {
        var result = await procedures.GetByEmailAsync(email.Trim());
        var account = result.Data?.Adapt<AccountDto>();
        return (new ProcedureResult<AccountDto>(result.StatusCode, result.Message, account), result.Data?.PasswordHash);
    }
}
