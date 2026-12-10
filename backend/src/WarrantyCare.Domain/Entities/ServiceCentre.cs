namespace WarrantyCare.Domain.Entities;

public sealed record ServiceCentre(Guid Id, string Name, string Address, bool IsActive);
