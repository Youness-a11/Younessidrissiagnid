using Younessidrissiagrnid.Data;
using Younessidrissiagrnid.Models;
using Younessidrissiagrnid.Services;

namespace Younessidrissiagrnid.Services
{
    public class LoanService : ILoanService
    {
        private readonly ApplicationDbContext _context;
        public LoanService(ApplicationDbContext context) => _context = context;

        public async Task<bool> CanBorrowBook(int memberId, int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.Stock <= 0) return false;
            var member = await _context.Members.FindAsync(memberId);
            if (member == null || !member.IsActive) return false;
            return true;
        }
    }
}