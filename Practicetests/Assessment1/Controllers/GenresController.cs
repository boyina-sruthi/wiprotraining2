using Assessment1.Models;
using Assessment1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;


namespace Assessment1.Controllers;

    public class GenresController:Controller
    {
    private readonly IUnitOfWork _uow;
    private readonly ILogger<GenresController> _logger;

    public GenresController(IUnitOfWork uow, ILogger<GenresController> logger)
    {
        _uow = uow; _logger = logger;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var genres = await _uow.Genres.GetAllAsync(
            filter: string.IsNullOrWhiteSpace(search) ? null : g => g.Name.Contains(search!),
            orderBy: q => q.OrderBy(g => g.Name));
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_List", genres);
        return View(genres);
    }

    public IActionResult Create() => PartialView("_CreateOrEdit", new Genre());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre model)
    {
        if (!ModelState.IsValid) return BadRequest(new { message = "Validation failed", errors = ModelState });
        try { await _uow.Genres.AddAsync(model); await _uow.SaveAsync(); return Ok(new { message = "Genre created" }); }
        catch (Exception ex) { _logger.LogError(ex, "Create genre failed"); return StatusCode(500, new { message = "Server error" }); }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var genre = await _uow.Genres.GetByIdAsync(id);
        if (genre == null) return NotFound();
        return PartialView("_CreateOrEdit", genre);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Genre model)
    {
        if (id != model.Id) return BadRequest(new { message = "Invalid" });
        if (!ModelState.IsValid) return BadRequest(new { message = "Validation failed", errors = ModelState });
        try { _uow.Genres.Update(model); await _uow.SaveAsync(); return Ok(new { message = "Genre updated" }); }
        catch (Exception ex) { _logger.LogError(ex, "Update genre failed"); return StatusCode(500, new { message = "Server error" }); }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var genre = await _uow.Genres.GetByIdAsync(id);
        if (genre == null) return NotFound();
        return PartialView("_DeleteConfirm", genre);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await _uow.Genres.GetByIdAsync(id);
        if (genre == null) return NotFound();
        try { _uow.Genres.Delete(genre); await _uow.SaveAsync(); return Ok(new { message = "Genre deleted" }); }
        catch (Exception ex) { _logger.LogError(ex, "Delete genre failed"); return StatusCode(500, new { message = "Server error" }); }
    }

}

