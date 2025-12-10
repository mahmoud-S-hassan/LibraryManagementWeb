using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementWeb.Services;

namespace LibraryManagementWeb.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanService _loanService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly ILogger<LoansController> _logger;

        public LoansController(ILoanService loanService, IBookService bookService, IMemberService memberService, ILogger<LoansController> logger)
        {
            _loanService = loanService;
            _bookService = bookService;
            _memberService = memberService;
            _logger = logger;
        }

        // GET: Loans
        public async Task<IActionResult> Index()
        {
            var loans = await _loanService.GetAllLoansAsync();
            return View(loans);
        }

        // GET: Loans/ActiveLoans
        public async Task<IActionResult> ActiveLoans()
        {
            var loans = await _loanService.GetAllLoansAsync();
            var activeLoans = loans.Where(l => !l.IsReturned()).ToList();
            return View(activeLoans);
        }

        // GET: Loans/OverdueLoans
        public async Task<IActionResult> OverdueLoans()
        {
            var overdueLoans = await _loanService.GetOverdueLoansAsync();
            return View(overdueLoans);
        }

        // GET: Loans/MemberLoans/5
        public async Task<IActionResult> MemberLoans(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            var loanHistory = await _loanService.GetLoanHistoryByMemberAsync(id.Value);
            ViewBag.MemberId = id.Value;
            ViewBag.MemberName = member.Name;

            return View(loanHistory);
        }

        // GET: Loans/BookLoans/5
        public async Task<IActionResult> BookLoans(int? id)
        {
            if (id == null)
                return NotFound();

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
                return NotFound();

            var loans = await _loanService.GetActiveLoansByBookAsync(id.Value);
            ViewBag.BookId = id.Value;
            ViewBag.BookTitle = book.Title;

            return View(loans);
        }

        // GET: Loans/Borrow
        public async Task<IActionResult> Borrow()
        {
            var members = await _memberService.GetMembersWithValidMembershipAsync();
            var books = await _bookService.GetAvailableBooksAsync();

            ViewBag.Members = new SelectList(members, "MemberId", "Name");
            ViewBag.Books = new SelectList(books, "BookId", "Title");

            return View();
        }

        // POST: Loans/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int memberId, int bookId)
        {
            try
            {
                var loan = await _loanService.BorrowBookAsync(memberId, bookId);
                TempData["SuccessMessage"] = "Book borrowed successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Borrow));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error borrowing book");
                TempData["ErrorMessage"] = "An error occurred while borrowing the book";
                return RedirectToAction(nameof(Borrow));
            }
        }

        // GET: Loans/Return/5
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null)
                return NotFound();

            var loan = await _loanService.GetLoanByIdAsync(id.Value);
            if (loan == null || loan.IsReturned())
                return NotFound();

            return View(loan);
        }

        // POST: Loans/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id)
        {
            try
            {
                var loan = await _loanService.ReturnBookAsync(id);
                TempData["SuccessMessage"] = "Book returned successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Return), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning book");
                TempData["ErrorMessage"] = "An error occurred while returning the book";
                return RedirectToAction(nameof(Return), new { id });
            }
        }

        // GET: Loans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var loan = await _loanService.GetLoanByIdAsync(id.Value);
            if (loan == null)
                return NotFound();

            return View(loan);
        }
    }
}

