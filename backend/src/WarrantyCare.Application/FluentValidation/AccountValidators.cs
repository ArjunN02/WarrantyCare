using FluentValidation;
using WarrantyCare.Application.Accounts;
using WarrantyCare.Application.Repairs;

namespace WarrantyCare.Application.FluentValidation;

public sealed class RegisterCustomerRequestValidator : AbstractValidator<RegisterCustomerRequest>
{
    public RegisterCustomerRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationMessages.EmailRequired).EmailAddress().WithMessage(ValidationMessages.EmailInvalid).MaximumLength(320).WithMessage(ValidationMessages.EmailTooLong);
        RuleFor(x => x.DisplayName).NotEmpty().WithMessage(ValidationMessages.DisplayNameRequired).MaximumLength(160).WithMessage(ValidationMessages.DisplayNameTooLong);
        RuleFor(x => x.Password).NotEmpty().WithMessage(ValidationMessages.PasswordRequired).MinimumLength(8).WithMessage(ValidationMessages.PasswordTooShort).MaximumLength(128).WithMessage(ValidationMessages.PasswordTooLong);
    }
}

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationMessages.EmailRequired).EmailAddress().WithMessage(ValidationMessages.EmailInvalid);
        RuleFor(x => x.Password).NotEmpty().WithMessage(ValidationMessages.PasswordRequired);
    }
}

public sealed class BootstrapAdminRequestValidator : AbstractValidator<BootstrapAdminRequest>
{
    public BootstrapAdminRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationMessages.EmailRequired).EmailAddress().WithMessage(ValidationMessages.EmailInvalid);
        RuleFor(x => x.DisplayName).NotEmpty().WithMessage(ValidationMessages.DisplayNameRequired).MaximumLength(160).WithMessage(ValidationMessages.DisplayNameTooLong);
        RuleFor(x => x.Password).NotEmpty().WithMessage(ValidationMessages.PasswordRequired).MinimumLength(12).WithMessage(ValidationMessages.BootstrapPasswordTooShort).MaximumLength(128).WithMessage(ValidationMessages.PasswordTooLong);
    }
}

public sealed class RegisterTechnicianRequestValidator : AbstractValidator<RegisterTechnicianRequest>
{
    public RegisterTechnicianRequestValidator()
    {
        RuleFor(x => x.ServiceCentreId).NotEmpty().WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Email).NotEmpty().WithMessage(ValidationMessages.EmailRequired).EmailAddress().WithMessage(ValidationMessages.EmailInvalid);
        RuleFor(x => x.DisplayName).NotEmpty().WithMessage(ValidationMessages.DisplayNameRequired).MaximumLength(160).WithMessage(ValidationMessages.DisplayNameTooLong);
        RuleFor(x => x.Password).NotEmpty().WithMessage(ValidationMessages.PasswordRequired).MinimumLength(8).WithMessage(ValidationMessages.PasswordTooShort).MaximumLength(128).WithMessage(ValidationMessages.PasswordTooLong);
    }
}

public sealed class CreateServiceCentreRequestValidator : AbstractValidator<CreateServiceCentreRequest>
{
    public CreateServiceCentreRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage(ValidationMessages.ServiceCentreNameRequired).MaximumLength(160).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Address).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(1000).WithMessage(ValidationMessages.Required);
    }
}

public sealed class CreateRepairRequestValidator : AbstractValidator<CreateRepairRequest>
{
    public CreateRepairRequestValidator()
    {
        RuleFor(x => x.RegisteredProductId).NotEmpty().WithMessage(ValidationMessages.Required);
        RuleFor(x => x.IssueDescription).NotEmpty().WithMessage(ValidationMessages.IssueDescriptionRequired).MaximumLength(2000).WithMessage(ValidationMessages.IssueDescriptionTooLong);
        RuleFor(x => x.IssueCategory).NotEmpty().WithMessage(ValidationMessages.IssueCategoryRequired).MaximumLength(100).WithMessage(ValidationMessages.Required);
    }
}

public sealed class SaveDiagnosisRequestValidator : AbstractValidator<SaveDiagnosisRequest>
{
    public SaveDiagnosisRequestValidator()
    {
        RuleFor(x => x.Fault).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(200).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Findings).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(4000).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.RecommendedAction).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(4000).WithMessage(ValidationMessages.Required);
    }
}

public sealed class SubmitEstimateRequestValidator : AbstractValidator<SubmitEstimateRequest>
{
    public SubmitEstimateRequestValidator()
    {
        RuleFor(x => x.LabourAmount).GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.AmountInvalid);
        RuleFor(x => x.Currency).NotEmpty().WithMessage(ValidationMessages.Required).Length(3).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Items).NotEmpty().WithMessage(ValidationMessages.ItemsRequired);
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.Description).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(200).WithMessage(ValidationMessages.Required);
            item.RuleFor(x => x.Quantity).GreaterThan(0).WithMessage(ValidationMessages.QuantityInvalid);
            item.RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.AmountInvalid);
        });
    }
}

public sealed class CompleteRepairRequestValidator : AbstractValidator<CompleteRepairRequest>
{
    public CompleteRepairRequestValidator() => RuleFor(x => x.Summary).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(4000).WithMessage(ValidationMessages.Required);
}

public sealed class RecordPartUsedRequestValidator : AbstractValidator<RecordPartUsedRequest>
{
    public RecordPartUsedRequestValidator()
    {
        RuleFor(x => x.PartName).NotEmpty().WithMessage(ValidationMessages.Required).MaximumLength(200).WithMessage(ValidationMessages.Required);
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage(ValidationMessages.QuantityInvalid);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0).WithMessage(ValidationMessages.AmountInvalid);
    }
}
