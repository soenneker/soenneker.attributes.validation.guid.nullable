using System.ComponentModel.DataAnnotations;
using Soenneker.Extensions.String;

namespace Soenneker.Attributes.Validation.Guid.Nullable;

/// <summary>
/// A validation attribute that ensures a nullable string is a valid, nullable GUID. If this value is not null, checks to make sure the GUID can be parsed. <para/>
/// If the value is null, this passes.
/// </summary> 
public class NullableGuidValidationAttribute : ValidationAttribute
{
    /// <summary>
    /// Builds the validation error message for the specified field.
    /// </summary>
    /// <param name="fieldName">Display name of the field that failed validation.</param>
    /// <returns>The text produced by get Error Message.</returns>
    public static string GetErrorMessage(string? fieldName)
    {
        if (fieldName == null)
            return "Field is not valid GUID";

        return $"Field \"{fieldName}\" is not valid GUID";
    }

    public override bool IsValid(object? value)
    {
        // Preserve dispatch to protected overrides on derived attributes.
        return GetType() == typeof(NullableGuidValidationAttribute) ? IsPopulated(value) : base.IsValid(value);
    }

    private static bool IsPopulated(object? value) => value is null || value is string text && text.IsValidPopulatedGuid();

    protected override ValidationResult? IsValid(object? value, ValidationContext? validationContext)
    {
        return IsPopulated(value) ? ValidationResult.Success : new ValidationResult(GetErrorMessage(validationContext?.MemberName));
    }
}
