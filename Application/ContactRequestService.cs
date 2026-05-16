using GPT5_5.Domain;
using GPT5_5.Infrastructure.Persistence;
using GPT5_5.ViewModels;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GPT5_5.Application;

public class ContactRequestService : IContactRequestService
{
    private readonly ApplicationDbContext _dbContext;

    public ContactRequestService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public string CreateSubmissionToken()
    {
        return Guid.NewGuid().ToString("N");
    }

    public async Task<ContactSubmissionResult> SubmitPublicContactRequestAsync(ContactFormViewModel model, CancellationToken cancellationToken = default)
    {
        var submissionToken = model.SubmissionToken.Trim();

        var isDuplicate = await _dbContext.ContactRequests
            .AsNoTracking()
            .AnyAsync(contactRequest => contactRequest.SubmissionToken == submissionToken, cancellationToken);

        if (isDuplicate)
        {
            return ContactSubmissionResult.Duplicate;
        }

        var contactRequest = new ContactRequest
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = NormalizeOptionalText(model.Phone),
            Message = model.Message.Trim(),
            SubmissionToken = submissionToken,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.ContactRequests.Add(contactRequest);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return ContactSubmissionResult.Duplicate;
        }

        return ContactSubmissionResult.Created;
    }

    public async Task<IReadOnlyList<ContactRequest>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ContactRequests
            .AsNoTracking()
            .OrderByDescending(contactRequest => contactRequest.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<ContactRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ContactRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(contactRequest => contactRequest.Id == id, cancellationToken);
    }

    public async Task<int> CreateAdminContactRequestAsync(AdminContactRequestFormViewModel model, CancellationToken cancellationToken = default)
    {
        var contactRequest = new ContactRequest
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Phone = NormalizeOptionalText(model.Phone),
            Message = model.Message.Trim(),
            Reply = NormalizeOptionalText(model.Reply),
            SubmissionToken = CreateSubmissionToken(),
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.ContactRequests.Add(contactRequest);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return contactRequest.Id;
    }

    public async Task<bool> UpdateAdminContactRequestAsync(int id, AdminContactRequestFormViewModel model, CancellationToken cancellationToken = default)
    {
        var contactRequest = await _dbContext.ContactRequests
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (contactRequest is null)
        {
            return false;
        }

        contactRequest.Name = model.Name.Trim();
        contactRequest.Email = model.Email.Trim();
        contactRequest.Phone = NormalizeOptionalText(model.Phone);
        contactRequest.Message = model.Message.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateReplyAsync(int id, AdminReplyViewModel model, CancellationToken cancellationToken = default)
    {
        var contactRequest = await _dbContext.ContactRequests
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (contactRequest is null)
        {
            return false;
        }

        contactRequest.Reply = NormalizeOptionalText(model.Reply);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var contactRequest = await _dbContext.ContactRequests
            .FirstOrDefaultAsync(request => request.Id == id, cancellationToken);

        if (contactRequest is null)
        {
            return false;
        }

        _dbContext.ContactRequests.Remove(contactRequest);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqliteException sqliteException
            && sqliteException.SqliteErrorCode == 19
            && sqliteException.SqliteExtendedErrorCode == 2067;
    }
}
