using GPT5_5.Domain;
using GPT5_5.ViewModels;

namespace GPT5_5.Application;

public interface IContactRequestService
{
    string CreateSubmissionToken();

    Task<ContactSubmissionResult> SubmitPublicContactRequestAsync(ContactFormViewModel model, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ContactRequest>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ContactRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CreateAdminContactRequestAsync(AdminContactRequestFormViewModel model, CancellationToken cancellationToken = default);

    Task<bool> UpdateAdminContactRequestAsync(int id, AdminContactRequestFormViewModel model, CancellationToken cancellationToken = default);

    Task<bool> UpdateReplyAsync(int id, AdminReplyViewModel model, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
