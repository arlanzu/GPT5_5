namespace GPT5_5.Domain;

public class ContactRequest
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? Reply { get; set; }

    public string SubmissionToken { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
