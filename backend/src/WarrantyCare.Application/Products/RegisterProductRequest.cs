using FluentValidation;
using WarrantyCare.Application.FluentValidation;

namespace WarrantyCare.Application.Products;

public sealed class RegisterProductRequest
{
    public Guid ProductModelId { get; init; }
    public Guid WarrantyPolicyId { get; init; }
    public string SerialNumber { get; init; } = string.Empty;
    public DateOnly PurchaseDate { get; init; }
}

public sealed class RegisterProductRequestValidator : AbstractValidator<RegisterProductRequest>
{
    public RegisterProductRequestValidator()
    {
        RuleFor(x => x.ProductModelId).NotEmpty().WithMessage(ValidationMessages.ProductModelRequired);
        RuleFor(x => x.WarrantyPolicyId).NotEmpty().WithMessage(ValidationMessages.WarrantyPolicyRequired);
        RuleFor(x => x.SerialNumber).NotEmpty().WithMessage(ValidationMessages.SerialNumberRequired)
            .MaximumLength(160).WithMessage(ValidationMessages.SerialNumberTooLong);
        RuleFor(x => x.PurchaseDate).NotEmpty().WithMessage(ValidationMessages.PurchaseDateRequired)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage(ValidationMessages.PurchaseDateInFuture);
    }
}

