using LiveTest2MVC.Data;
using LiveTest2MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LiveTest2MVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookDbContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(BookDbContext context, ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Books/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var books = await _context.Books.ToListAsync();
                return View(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving the list of books.");
                TempData["ErrorMessage"] = "An error occurred while loading the books. Please try again later.";
                return View(new List<Book>());
            }
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Invalid book ID.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"Book with ID {id} was not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving book details for ID: {id}");
                TempData["ErrorMessage"] = "An error occurred while loading the book details. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Author,Price")] Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(book);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Book created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database error occurred while creating a new book.");
                    ModelState.AddModelError("", "Unable to save changes to the database. Please try again.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred while creating a new book.");
                    ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                }
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Invalid book ID.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _context.Books.FindAsync(id);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"Book with ID {id} was not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving book for editing. ID: {id}");
                TempData["ErrorMessage"] = "An error occurred while loading the book. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,Price")] Book book)
        {
            if (id != book.Id)
            {
                TempData["ErrorMessage"] = "Book ID mismatch.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Book updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!BookExists(book.Id))
                    {
                        _logger.LogWarning(ex, $"Book with ID {id} was not found during update.");
                        TempData["ErrorMessage"] = $"Book with ID {id} was not found.";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        _logger.LogError(ex, $"Concurrency error occurred while updating book ID: {id}");
                        ModelState.AddModelError("", "The book was modified by another user. Please reload and try again.");
                    }
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, $"Database error occurred while updating book ID: {id}");
                    ModelState.AddModelError("", "Unable to save changes to the database. Please try again.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"An unexpected error occurred while updating book ID: {id}");
                    ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
                }
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                TempData["ErrorMessage"] = "Invalid book ID.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"Book with ID {id} was not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while retrieving book for deletion. ID: {id}");
                TempData["ErrorMessage"] = "An error occurred while loading the book. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);

                if (book == null)
                {
                    TempData["ErrorMessage"] = $"Book with ID {id} was not found.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, $"Database error occurred while deleting book ID: {id}");
                TempData["ErrorMessage"] = "Unable to delete the book. It may be referenced by other records.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unexpected error occurred while deleting book ID: {id}");
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the book. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.Id == id);
        }
    }
}
