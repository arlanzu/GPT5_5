namespace GPT5_5.Domain;

public static class ContactRequestConstraints
{
    public const int NameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int PhoneMaxLength = 30;
    public const int MessageMaxLength = 2000;
    public const int ReplyMaxLength = 2000;
    public const int SubmissionTokenMaxLength = 64;
}
