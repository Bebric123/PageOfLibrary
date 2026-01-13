using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5.Models;

namespace WebApplication5.Services
{
    public interface IReaderService
    {
        List<UserModel> GetAll();
        UserModel GetById(int id);
        void Add(UserModel reader);
        void Delete(int id);
        List<LoanModel> GetReaderHistory(int readerId);
        List<UserModel> GetActiveReaders();
    }

    public class ReaderService : IReaderService
    {
        private readonly LibraryContext _db;

        public ReaderService(LibraryContext db)
        {
            _db = db;
        }

        public List<UserModel> GetAll() => _db.Readers.ToList();

        public UserModel GetById(int id) => _db.Readers.Find(id);

        public void Add(UserModel reader)
        {
            _db.Readers.Add(reader);
            _db.SaveChanges();
        }

        public void Delete(int id)
        {
            var reader = _db.Readers.Find(id);
            if (reader != null)
            {

                _db.Readers.Remove(reader);
                _db.SaveChanges();
            }
        }

        public List<LoanModel> GetReaderHistory(int readerId)
        {
            return _db.Loans
                .Include("Book")
                .Where(l => l.ReaderId == readerId)
                .OrderByDescending(l => l.IssueDate)
                .ToList();
        }

        public List<UserModel> GetActiveReaders()
        {
            return _db.Readers
                .Where(r => r.Loans.Any(l => l.ReturnDate == null))
                .ToList();
        }
    }
}