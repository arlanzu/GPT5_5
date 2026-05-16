using GPT5_5.Domain;
using Microsoft.EntityFrameworkCore;

namespace GPT5_5.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ContactRequest> ContactRequests => Set<ContactRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ContactRequest>(entity =>
        {
            entity.HasKey(contactRequest => contactRequest.Id);

            entity.Property(contactRequest => contactRequest.Name)
                .IsRequired()
                .HasMaxLength(ContactRequestConstraints.NameMaxLength);

            entity.Property(contactRequest => contactRequest.Email)
                .IsRequired()
                .HasMaxLength(ContactRequestConstraints.EmailMaxLength);

            entity.Property(contactRequest => contactRequest.Phone)
                .HasMaxLength(ContactRequestConstraints.PhoneMaxLength);

            entity.Property(contactRequest => contactRequest.Message)
                .IsRequired()
                .HasMaxLength(ContactRequestConstraints.MessageMaxLength);

            entity.Property(contactRequest => contactRequest.Reply)
                .HasMaxLength(ContactRequestConstraints.ReplyMaxLength);

            entity.Property(contactRequest => contactRequest.SubmissionToken)
                .IsRequired()
                .HasMaxLength(ContactRequestConstraints.SubmissionTokenMaxLength);

            entity.Property(contactRequest => contactRequest.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(contactRequest => contactRequest.SubmissionToken)
                .IsUnique();
        });
    }
}
