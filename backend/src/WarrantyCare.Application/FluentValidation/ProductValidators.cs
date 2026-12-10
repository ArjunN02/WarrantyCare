using FluentValidation;
using WarrantyCare.Application.Products;

namespace WarrantyCare.Application.FluentValidation;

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

public sealed class CreateProductModelRequestValidator : AbstractValidator<CreateProductModelRequest>
{
    public CreateProductModelRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(160).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Manufacturer).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(160).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.ModelNumber).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(100).WithMessage(ValidationMessages.Required);
    }
}

public sealed class CreateWarrantyPolicyRequestValidator : AbstractValidator<CreateWarrantyPolicyRequest>
{
    public CreateWarrantyPolicyRequestValidator()
    {
        RuleFor(x => x.ProductModelId).NotEmpty().WithMessage(ValidationMessages.ProductModelRequired);
        RuleFor(x => x.Name).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(160).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.DurationInMonths).InclusiveBetween(1, 120).WithMessage(ValidationMessages.WarrantyDurationInvalid);
    }
}
