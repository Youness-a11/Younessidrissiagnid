using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;

namespace Younessidrissiagrnid.Controllers
{
    public class MyLoansController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoanService _loanService;

        public MyLoansController(ApplicationDbContext context, ILoanService loanService)
        {
            _context = context;
            _loanService = loanService;
        }

        public async Task<IActionResult> Index()
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");

            var loans = await _context.Loans
                .Include(l => l.Book)
                .Where(l => l.MemberId == memberId.Value)
                .OrderByDescending(l => l.BorrowDate)
                .ToListAsync();

            return View(loans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int loanId)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");

            var loan = await _context.Loans.FindAsync(loanId);
            if (loan == null || loan.MemberId != memberId.Value)
                return RedirectToAction("Index");

            var result = await _loanService.ReturnBook(loanId);
            TempData[result.Success ? "Success" : "Error"] = result.Message;

            return RedirectToAction("Index");
        }
    }
}