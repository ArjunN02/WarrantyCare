namespace WarrantyCare.Application.FluentValidation;

public static class ValidationMessages
{
    public const string EmailRequired = "Email is required.";
    public const string EmailInvalid = "Enter a valid email address.";
    public const string EmailTooLong = "Email cannot exceed 320 characters.";
    public const string DisplayNameRequired = "Name is required.";
    public const string DisplayNameTooLong = "Name cannot exceed 160 characters.";
    public const string PasswordRequired = "Password is required.";
    public const string PasswordTooShort = "Password must contain at least 8 characters.";
    public const string PasswordTooLong = "Password cannot exceed 128 characters.";
    public const string BootstrapPasswordTooShort = "Bootstrap admin password must contain at least 12 characters.";
    public const string IssueDescriptionRequired = "Describe the issue.";
    public const string IssueDescriptionTooLong = "Issue description cannot exceed 2000 characters.";
    public const string IssueCategoryRequired = "Choose an issue category.";
    public const string Required = "This field is required.";
    public const string AmountInvalid = "Amount must be zero or greater.";
    public const string ItemsRequired = "Add at least one estimate item.";
    public const string QuantityInvalid = "Quantity must be greater than zero.";
    public const string WarrantyDurationInvalid = "Warranty duration must be between 1 and 120 months.";
    public const string ServiceCentreNameRequired = "Service centre name is required.";
    public const string ProductModelRequired = "Select a product model.";
    public const string WarrantyPolicyRequired = "Select a warranty policy.";
    public const string SerialNumberRequired = "Enter the product serial number.";
    public const string SerialNumberTooLong = "Serial number cannot exceed 160 characters.";
    public const string PurchaseDateRequired = "Enter the purchase date.";
    public const string PurchaseDateInFuture = "Purchase date cannot be in the future.";
}
