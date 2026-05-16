using GPT5_5.Application;
using GPT5_5.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GPT5_5.Controllers;

public class ContactController : Controller
{
    private readonly IContactRequestService _contactRequestService;

    public ContactController(IContactRequestService contactRequestService)
    {
        _contactRequestService = contactRequestService;
    }

    [HttpGet]
    public IActionResult Contact()
    {
        var model = new ContactFormViewModel
        {
            SubmissionToken = _contactRequestService.CreateSubmissionToken()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _contactRequestService.SubmitPublicContactRequestAsync(model, cancellationToken);
        TempData["ContactSubmissionStatus"] = result == ContactSubmissionResult.Duplicate
            ? "This request was already received. No duplicate was created."
            : "Your contact request was received successfully.";

        return RedirectToAction("Index", "ThankYou");
    }
}
