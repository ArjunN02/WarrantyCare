namespace WarrantyCare.Application.Accounts;

public sealed record RegisterCustomerRequest(string Email, string DisplayName, string Password);
public sealed record LoginRequest(string Email, string Password);
public sealed record AccountDto(Guid Id, string Email, string DisplayName, string Role);
public sealed record LoginDto(AccountDto Account, string AccessToken);
public sealed record BootstrapAdminRequest(string Email, string DisplayName, string Password);
public sealed record RegisterTechnicianRequest(Guid ServiceCentreId, string Email, string DisplayName, string Password);
public sealed record TechnicianDto(Guid Id, string DisplayName, string Email, Guid ServiceCentreId);
public sealed record CreateServiceCentreRequest(string Name, string Address);
public sealed record ServiceCentreDto(Guid Id, string Name, string Address, bool IsActive);
