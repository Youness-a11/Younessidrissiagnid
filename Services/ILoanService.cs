using System.Threading.Tasks;
using Younessidrissiagrnid.Models;

namespace Younessidrissiagrnid.Services
{
    public interface ILoanService
    {
        Task<bool> CanBorrowBook(int memberId, int bookId);
        Task<(bool Success, string Message)> ReturnBook(int loanId);
    }
}