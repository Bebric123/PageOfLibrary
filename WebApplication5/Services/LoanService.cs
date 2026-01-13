using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebApplication5.Models;

namespace WebApplication5.Services
{
    public interface ILoanService
    {
        List<LoanModel> GetAll();
        List<LoanModel> GetActiveLoans();
        void Create(LoanModel loan);
        void ReturnLoan(int id);
        List<BookModel> GetAvailableBooks();
        List<UserModel> GetAllReaders();
    }

    public class LoanService : ILoanService
    {
        private readonly LibraryContext _db;

        public LoanService(LibraryContext db)
        {
            _db = db;
        }

        public List<LoanModel> GetAll()
        {
            return _db.Loans
                .Include("Book")
                .Include("Reader")
                .ToList();
        }

        public List<LoanModel> GetActiveLoans()
        {
            return _db.Loans
                .Include("Book")
                .Include("Reader")
                .Where(l => l.ReturnDate == null)
                .ToList();
        }

        public void Create(LoanModel loan)
        {
            loan.ReturnDate = null;
            if (loan.IssueDate < new DateTime(1753, 1, 1) || loan.IssueDate > new DateTime(9999, 12, 31))
            {
                loan.IssueDate = DateTime.Today;
            }

            var book = _db.Books.Find(loan.BookId);
            if (book != null && book.Quantity > 0)
            {
                book.Quantity--;
                _db.Entry(book).State = EntityState.Modified;
            }

            _db.Loans.Add(loan);
            _db.SaveChanges();
        }

        public void ReturnLoan(int id)
        {
            var loan = _db.Loans
            .Include(l => l.Book)
            .FirstOrDefault(l => l.Id == id);

            if (loan != null && loan.ReturnDate == null)
            {
                loan.ReturnDate = DateTime.Today;

                if (loan.Book != null)
                {
                    loan.Book.Quantity++;
                }

                _db.SaveChanges();
            }
        }

        public List<BookModel> GetAvailableBooks()
        {
            return _db.Books
                .Where(b => b.Quantity > 0)
                .ToList();
        }

        public List<UserModel> GetAllReaders()
        {
            return _db.Readers.ToList();
        }
    }
}