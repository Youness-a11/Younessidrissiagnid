using Microsoft.EntityFrameworkCore;
using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;

namespace Younessidrissiagrnid.Services
{
    public class LoanService : ILoanService
    {
        private readonly ApplicationDbContext _context;
        private const decimal FinePerDay = 5m;
        public LoanService(ApplicationDbContext context) => _context = context;

        public async Task<bool> CanBorrowBook(int memberId, int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.Stock <= 0) return false;
            var member = await _context.Members.FindAsync(memberId);
            if (member == null || !member.IsActive) return false;

            var activeLoans = await _context.Loans
               .CountAsync(l => l.MemberId == memberId && l.Status == LoanStatus.EnCours);
            if (activeLoans >= 5) return false;

            // Règle métier : pas d'amendes impayées
            var hasUnpaidFines = await _context.Fines
                .AnyAsync(f => f.MemberId == memberId && !f.IsPaid);
            if (hasUnpaidFines) return false;



            return true;
        }

        public async Task<(bool Success, string Message)> ReturnBook(int loanId)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            if (loan == null) return (false, "Emprunt introuvable.");
            if (loan.Status == LoanStatus.Rendue) return (false, "Ce livre a déjà été rendu.");

            loan.ReturnDate = DateTime.Now;
            loan.Status = LoanStatus.Rendue;

            if (loan.Book != null)
                loan.Book.Stock++;

            // Calcul d'amende si retour en retard
            string message = "Livre rendu avec succès.";
            if (loan.ReturnDate > loan.DueDate)
            {
                var daysLate = (loan.ReturnDate.Value - loan.DueDate).Days;
                if (daysLate > 0)
                {
                    var amount = daysLate * FinePerDay;
                    var fine = new Fine
                    {
                        LoanId = loan.Id,
                        MemberId = loan.MemberId,
                        Amount = amount,
                        IsPaid = false,
                        CreatedAt = DateTime.Now
                    };
                    _context.Fines.Add(fine);
                    message = $"Livre rendu avec {daysLate} jour(s) de retard. Amende : {amount}.";
                }
            }

            await _context.SaveChangesAsync();
            return (true, message);
        }
    }
}