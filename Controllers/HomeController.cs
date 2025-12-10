using Microsoft.AspNetCore.Mvc;
using LibraryManagementWeb.Services;

namespace LibraryManagementWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;
        private readonly ILoanService _loanService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IBookService bookService, IMemberService memberService, ILoanService loanService, ILogger<HomeController> logger)
        {
            _bookService = bookService;
            _memberService = memberService;
            _loanService = loanService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalBooks = (await _bookService.GetAllBooksAsync()).Count;
            ViewBag.AvailableBooks = (await _bookService.GetAvailableBooksAsync()).Count;
            ViewBag.TotalMembers = (await _memberService.GetAllMembersAsync()).Count;
            ViewBag.ActiveMembers = (await _memberService.GetMembersWithValidMembershipAsync()).Count;
            ViewBag.TotalLoans = (await _loanService.GetAllLoansAsync()).Count;
            ViewBag.OverdueLoans = (await _loanService.GetOverdueLoansAsync()).Count;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}

