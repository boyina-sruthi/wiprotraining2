using Assessment1.Models;
using Assessment1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Assessment1.ViewModels;


namespace Assessment1.Controllers;

public class BooksController:Controller
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IUnitOfWork uow, ILogger<BooksController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // GET: /Books
    public async Task<IActionResult> Index(string? search, int? authorId, int page = 1, int pageSize = 10, string? sortBy = null, bool desc = false)
    {
        var (items, total) = await _uow.Books.GetPagedAsync(search, authorId, page, pageSize, sortBy, desc);
        ViewBag.Total = total;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Search = search;
        ViewBag.AuthorId = authorId;
        ViewBag.SortBy = sortBy;
        ViewBag.Desc = desc;
        ViewBag.Authors = await _uow.Authors.GetAllAsync(orderBy: q => q.OrderBy(a => a.Name));

        // First load renders full page; subsequent AJAX swaps the _List partial
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_List", items);

        return View(items);
    }

    // GET (AJAX): /Books/Create
    public async Task<IActionResult> Create()
    {
        var vm = new BookEditVm
        {
            Authors = await _uow.Authors.GetAllAsync(orderBy: q => q.OrderBy(a => a.Name)),
            Genres = await _uow.Genres.GetAllAsync(orderBy: q => q.OrderBy(g => g.Name))
        };
        return PartialView("_CreateOrEdit", vm);
    }

    // POST (AJAX): /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookEditVm vm)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Validation failed", errors = ModelState });

        try
        {
            var book = new Book
            {
                Title = vm.Title,
                Isbn = vm.Isbn,
                PublishedYear = vm.PublishedYear,
                AuthorId = vm.AuthorId
            };

            await _uow.Books.AddAsync(book);
            await _uow.SaveAsync();
            await _uow.Books.UpdateGenresAsync(book, vm.GenreIds);
            await _uow.SaveAsync();

            return Ok(new { message = "Book created" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create book failed");
            return StatusCode(500, new { message = "Server error while creating the book." });
        }
    }

    // GET (AJAX): /Books/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _uow.Books.GetByIdAsync(id, b => b.Genres);
        if (book == null) return NotFound();

        var vm = new BookEditVm
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublishedYear = book.PublishedYear,
            AuthorId = book.AuthorId,
            GenreIds = book.Genres.Select(g => g.Id).ToList(),
            Authors = await _uow.Authors.GetAllAsync(orderBy: q => q.OrderBy(a => a.Name)),
            Genres = await _uow.Genres.GetAllAsync(orderBy: q => q.OrderBy(g => g.Name))
        };
        return PartialView("_CreateOrEdit", vm);
    }

    // POST (AJAX): /Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookEditVm vm)
    {
        if (id != vm.Id) return BadRequest(new { message = "Invalid request." });
        if (!ModelState.IsValid) return BadRequest(new { message = "Validation failed", errors = ModelState });

        var book = await _uow.Books.GetByIdAsync(id);
        if (book == null) return NotFound();

        try
        {
            book.Title = vm.Title;
            book.Isbn = vm.Isbn;
            book.PublishedYear = vm.PublishedYear;
            book.AuthorId = vm.AuthorId;

            _uow.Books.Update(book);
            await _uow.SaveAsync();
            await _uow.Books.UpdateGenresAsync(book, vm.GenreIds);
            await _uow.SaveAsync();

            return Ok(new { message = "Book updated" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update book failed");
            return StatusCode(500, new { message = "Server error while updating the book." });
        }
    }

    // GET (AJAX): /Books/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _uow.Books.GetByIdAsync(id, b => b.Author);
        if (book == null) return NotFound();
        return PartialView("_DeleteConfirm", book);
    }

    // POST (AJAX): /Books/DeleteConfirmed/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _uow.Books.GetByIdAsync(id);
        if (book == null) return NotFound();

        try
        {
            _uow.Books.Delete(book);
            await _uow.SaveAsync();
            return Ok(new { message = "Book deleted" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete book failed");
            return StatusCode(500, new { message = "Server error while deleting the book." });
        }
    }
}
