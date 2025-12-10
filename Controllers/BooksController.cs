using Microsoft.AspNetCore.Mvc;
using LibraryManagementWeb.Models;
using LibraryManagementWeb.Services;

namespace LibraryManagementWeb.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ILoanService _loanService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILoanService loanService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _loanService = loanService;
            _logger = logger;
        }

        // GET: Books
        public async Task<IActionResult> Index(string searchTerm = "")
        {
            List<Book> books;
            
            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = await _bookService.SearchBooksAsync(searchTerm);
                ViewBag.SearchTerm = searchTerm;
            }
            else
            {
                books = await _bookService.GetAllBooksAsync();
            }

            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,Description,TotalCopies,Price")] Book book)
        {
            if (ModelState.IsValid)
            {
                book.AvailableCopies = book.TotalCopies;
                await _bookService.AddBookAsync(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Author,Description,TotalCopies,AvailableCopies,Price")] Book book)
        {
            if (id != book.BookId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _bookService.UpdateBookAsync(book);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating book");
                    ModelState.AddModelError("", "Error updating book");
                }
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _bookService.DeleteBookAsync(id);
            
            if (!success)
            {
                TempData["ErrorMessage"] = "Cannot delete book with active loans";
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Book deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}

