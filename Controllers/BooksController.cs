using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;

namespace Younessidrissiagrnid.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILoanService _loanService;

        public BooksController(ApplicationDbContext context, ILoanService loanService)
        {
            _context = context;
            _loanService = loanService;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("MemberId") == null)
                return RedirectToAction("Login", "Account");

            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Stock > 0)
                .ToListAsync();

            return View(books);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");

            var canBorrow = await _loanService.CanBorrowBook(memberId.Value, bookId);
            if (!canBorrow)
            {
                TempData["Error"] = "Impossible d'emprunter ce livre (stock épuisé ou compte inactif).";
                return RedirectToAction("Index");
            }

            var book = await _context.Books.FindAsync(bookId);
            book!.Stock--;

            var loan = new Loan
            {
                BookId = bookId,
                MemberId = memberId.Value,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Status = LoanStatus.EnCours
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre emprunté avec succès !";
            return RedirectToAction("Index");
        }
    }
}