using GPT5_5.Application;
using GPT5_5.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GPT5_5.Controllers;

public class AdminController : Controller
{
    private readonly IContactRequestService _contactRequestService;

    public AdminController(IContactRequestService contactRequestService)
    {
        _contactRequestService = contactRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var contactRequests = await _contactRequestService.GetAllAsync(cancellationToken);
        return View(contactRequests);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AdminContactRequestFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminContactRequestFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var id = await _contactRequestService.CreateAdminContactRequestAsync(model, cancellationToken);

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var contactRequest = await _contactRequestService.GetByIdAsync(id, cancellationToken);

        if (contactRequest is null)
        {
            return NotFound();
        }

        var model = new AdminContactRequestFormViewModel
        {
            Name = contactRequest.Name,
            Email = contactRequest.Email,
            Phone = contactRequest.Phone,
            Message = contactRequest.Message,
            Reply = contactRequest.Reply
        };

        ViewData["ContactRequestId"] = id;

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AdminContactRequestFormViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ContactRequestId"] = id;
            return View(model);
        }

        var updated = await _contactRequestService.UpdateAdminContactRequestAsync(id, model, cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var contactRequest = await _contactRequestService.GetByIdAsync(id, cancellationToken);

        return contactRequest is null ? NotFound() : View(contactRequest);
    }

    [HttpGet]
    public async Task<IActionResult> Reply(int id, CancellationToken cancellationToken)
    {
        var contactRequest = await _contactRequestService.GetByIdAsync(id, cancellationToken);

        if (contactRequest is null)
        {
            return NotFound();
        }

        var model = new AdminReplyViewModel
        {
            Id = contactRequest.Id,
            Reply = contactRequest.Reply
        };

        ViewData["ContactRequestName"] = contactRequest.Name;

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, AdminReplyViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["ContactRequestName"] = "request";
            return View(model);
        }

        var updated = await _contactRequestService.UpdateReplyAsync(id, model, cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _contactRequestService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
