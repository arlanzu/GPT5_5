using System.ComponentModel.DataAnnotations;
using GPT5_5.Domain;

namespace GPT5_5.ViewModels;

public class AdminContactRequestFormViewModel : IValidatableObject
{
    [Required]
    [StringLength(ContactRequestConstraints.NameMaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(ContactRequestConstraints.EmailMaxLength)]
    public string Email { get; set; } = string.Empty;

    [StringLength(ContactRequestConstraints.PhoneMaxLength)]
    [Display(Name = "Phone (optional)")]
    public string? Phone { get; set; }

    [Required]
    [StringLength(ContactRequestConstraints.MessageMaxLength)]
    public string Message { get; set; } = string.Empty;

    [StringLength(ContactRequestConstraints.ReplyMaxLength)]
    [Display(Name = "Reply (optional)")]
    public string? Reply { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        return RequiredTextValidation.Validate(
            (Name, nameof(Name)),
            (Email, nameof(Email)),
            (Message, nameof(Message)));
    }
}
