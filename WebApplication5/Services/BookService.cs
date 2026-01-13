using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebApplication5.Models;

namespace WebApplication5.Services
{
    public interface IBookService
    {
        List<BookModel> GetAll();
        List<BookModel> GetByAuthor(string author);
        BookModel GetById(int id);
        void Add(BookModel book);
        void Update(BookModel book);
        void Delete(int id);
        List<BookModel> GetTopBooks();
    }

    public class BookService : IBookService
    {
        private readonly LibraryContext _db;

        public BookService(LibraryContext db)
        {
            _db = db;
        }

        public List<BookModel> GetAll() => _db.Books.ToList();

        public List<BookModel> GetByAuthor(string author)
        {
            return _db.Books
                .Where(b => b.Author.Contains(author))
                .ToList();
        }

        public BookModel GetById(int id) => _db.Books.Find(id);

        public void Add(BookModel book)
        {
            _db.Books.Add(book);
            _db.SaveChanges();
        }

        public void Update(BookModel book)
        {
            var existingBook = _db.Books.Find(book.Id);
            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.Year = book.Year;
                existingBook.Quantity = book.Quantity;

                _db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null)
            {
                _db.Books.Remove(book);
                _db.SaveChanges();
            }
        }

        public List<BookModel> GetTopBooks()
        {
            return _db.Books
                .OrderByDescending(b => b.Loans.Count)
                .Take(5)
                .ToList();
        }
    }
}