using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagnid.Models;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;

namespace Younessidrissiagnid.Controllers
{
    public class AdminBooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminBooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Vérification : l'utilisateur doit être admin
        private bool IsAdmin()
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return false;
            var member = _context.Members.Find(memberId);
            return member != null && member.IsAdmin;
        }

        // GET: /AdminBooks
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToListAsync();

            return View(books);
        }

        // GET: /AdminBooks/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var vm = new BookFormViewModel
            {
                Authors = _context.Authors.ToList(),
                Categories = _context.Categories.ToList()
            };
            return View(vm);
        }

        // POST: /AdminBooks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookFormViewModel model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Authors = _context.Authors.ToList();
                model.Categories = _context.Categories.ToList();
                return View(model);
            }

            var book = new Book
            {
                Title = model.Title,
                Isbn = model.Isbn,
                Stock = model.Stock,
                AuthorId = model.AuthorId,
                CategoryId = model.CategoryId
            };
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre ajouté avec succès !";
            return RedirectToAction("Index");
        }

        // GET: /AdminBooks/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            var vm = new BookFormViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Isbn = book.Isbn,
                Stock = book.Stock,
                AuthorId = book.AuthorId,
                CategoryId = book.CategoryId,
                Authors = _context.Authors.ToList(),
                Categories = _context.Categories.ToList()
            };
            return View(vm);
        }

        // POST: /AdminBooks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookFormViewModel model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Authors = _context.Authors.ToList();
                model.Categories = _context.Categories.ToList();
                return View(model);
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            book.Title = model.Title;
            book.Isbn = model.Isbn;
            book.Stock = model.Stock;
            book.AuthorId = model.AuthorId;
            book.CategoryId = model.CategoryId;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Livre modifié avec succès !";
            return RedirectToAction("Index");
        }

        // POST: /AdminBooks/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre supprimé !";
            return RedirectToAction("Index");
        }
    }
}