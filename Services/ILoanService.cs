using System.Threading.Tasks;

namespace Younessidrissiagrnid.Services
{
    public interface ILoanService
    {
        Task<bool> CanBorrowBook(int memberId, int bookId);
    }
}