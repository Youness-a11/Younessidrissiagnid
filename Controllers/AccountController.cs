using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;
using Younessidrissiagrnid.Data;

namespace Younessidrissiagrnid.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(MemberCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Members.AnyAsync(m => m.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                return View(model);
            }

            var member = new Member
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = PasswordHasher.Hash(model.Password),
                RegistrationDate = DateTime.Now,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login() => View();

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Email == email);

            if (member == null || !PasswordHasher.Verify(password, member.PasswordHash))
            {
                ViewBag.Error = "Email ou mot de passe incorrect.";
                return View();
            }

            if (!member.IsActive)
            {
                ViewBag.Error = "Votre compte est suspendu.";
                return View();
            }

            // Stockage en session
            HttpContext.Session.SetInt32("MemberId", member.Id);
            HttpContext.Session.SetString("MemberName", member.FullName);
            HttpContext.Session.SetString("IsAdmin", member.IsAdmin.ToString());

            // Redirection selon le rôle
            if (member.IsAdmin)
                return RedirectToAction("Index", "AdminBooks");

            return RedirectToAction("Index", "Books");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}