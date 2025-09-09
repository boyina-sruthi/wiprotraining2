using Assessment1.Models;
using Assessment1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;


namespace Assessment1.Controllers;

public class AuthorsController:Controller
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<AuthorsController> _logger;

    public AuthorsController(IUnitOfWork uow, ILogger<AuthorsController> logger)
    {
        _uow = uow; _logger = logger;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var authors = await _uow.Authors.GetAllAsync(
            filter: string.IsNullOrWhiteSpace(search) ? null : a => a.Name.Contains(search!),
            orderBy: q => q.OrderBy(a => a.Name));
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_List", authors);
        return View(authors);
    }

    public IActionResult Create() => PartialView("_CreateOrEdit", new Author());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author model)
    {
        if (!ModelState.IsValid) return BadRequest(new { message = "Validation failed", errors = ModelState });
        try { await _uow.Authors.AddAsync(model); await _uow.SaveAsync(); return Ok(new { message = "Author created" }); }
        catch (Exception ex) { _logger.LogError(ex, "Create author failed"); return StatusCode(500, new { message = "Server error" }); }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author == null) return NotFound();
        return PartialView("_CreateOrEdit", author);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Author model)
    {
        if (id != model.Id) return BadRequest(new { message = "Invalid" });
        if (!ModelState.IsValid) return BadRequest(new { message = "Validation failed", errors = ModelState });
        try { _uow.Authors.Update(model); await _uow.SaveAsync(); return Ok(new { message = "Author updated" }); }
        catch (Exception ex) { _logger.LogError(ex, "Update author failed"); return StatusCode(500, new { message = "Server error" }); }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author == null) return NotFound();
        return PartialView("_DeleteConfirm", author);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var author = await _uow.Authors.GetByIdAsync(id);
        if (author == null) return NotFound();
        try { _uow.Authors.Delete(author); await _uow.SaveAsync(); return Ok(new { message = "Author deleted" }); }
        catch (Exception ex) { _logger.LogError(ex, "Delete author failed"); return StatusCode(500, new { message = "Server error" }); }
    }
}
