using Microsoft.AspNetCore.Mvc;
using LibraryManagementWeb.Models;
using LibraryManagementWeb.Services;

namespace LibraryManagementWeb.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly ILoanService _loanService;
        private readonly ILogger<MembersController> _logger;

        public MembersController(IMemberService memberService, ILoanService loanService, ILogger<MembersController> logger)
        {
            _memberService = memberService;
            _loanService = loanService;
            _logger = logger;
        }

        // GET: Members
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllMembersAsync();
            return View(members);
        }

        // GET: Members/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }

        // GET: Members/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Members/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,MembershipExpiry")] Member member)
        {
            if (ModelState.IsValid)
            {
                await _memberService.AddMemberAsync(member);
                TempData["SuccessMessage"] = "Member created successfully";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // GET: Members/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }

        // POST: Members/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MemberId,Name,Email,MembershipExpiry")] Member member)
        {
            if (id != member.MemberId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _memberService.UpdateMemberAsync(member);
                    TempData["SuccessMessage"] = "Member updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating member");
                    ModelState.AddModelError("", "Error updating member");
                }
            }
            return View(member);
        }

        // GET: Members/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _memberService.GetMemberByIdAsync(id.Value);
            if (member == null)
                return NotFound();

            return View(member);
        }

        // POST: Members/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _memberService.DeleteMemberAsync(id);
            
            if (!success)
            {
                TempData["ErrorMessage"] = "Cannot delete member";
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}

