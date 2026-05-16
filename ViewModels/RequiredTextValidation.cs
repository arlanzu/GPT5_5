using System.ComponentModel.DataAnnotations;

namespace GPT5_5.ViewModels;

internal static class RequiredTextValidation
{
    public static IEnumerable<ValidationResult> Validate(params (string? Value, string FieldName)[] fields)
    {
        foreach (var field in fields)
        {
            if (string.IsNullOrWhiteSpace(field.Value))
            {
                yield return new ValidationResult($"The {field.FieldName} field is required.", [field.FieldName]);
            }
        }
    }
}
