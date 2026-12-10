namespace WarrantyCare.Domain.Entities;

public sealed record UserAccount(Guid Id, string Email, string DisplayName, string PasswordHash, string Role, bool IsActive);
