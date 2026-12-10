namespace WarrantyCare.Application.FluentValidation;

public static class ValidationMessages
{
    public const string Required = "This field is required.";
    public const string ProductModelRequired = "Select a product model.";
    public const string WarrantyPolicyRequired = "Select a warranty policy.";
    public const string SerialNumberRequired = "Enter the product serial number.";
    public const string SerialNumberTooLong = "Serial number cannot exceed 160 characters.";
    public const string PurchaseDateRequired = "Enter the purchase date.";
    public const string PurchaseDateInFuture = "Purchase date cannot be in the future.";
}
