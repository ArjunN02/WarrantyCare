namespace WarrantyCare.Domain.Entities;

public sealed record TechnicianAccount(Guid Id, string DisplayName, string Email, Guid ServiceCentreId);
