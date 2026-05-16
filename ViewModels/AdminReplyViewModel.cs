using System.ComponentModel.DataAnnotations;
using GPT5_5.Domain;

namespace GPT5_5.ViewModels;

public class AdminReplyViewModel
{
    public int Id { get; set; }

    [StringLength(ContactRequestConstraints.ReplyMaxLength)]
    [Display(Name = "Reply (optional)")]
    public string? Reply { get; set; }
}
