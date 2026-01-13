using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5.Models;

namespace WebApplication5.Controllers
{
    public class HomeController : Controller
    {
        //private readonly BooksContext booksContext = new BooksContext();
        //private readonly UserContext userContext = new UserContext();
        //public HomeController() 
        //{
        //    if (!booksContext.Books.Any())
        //    {
        //        booksContext.Books.Add(new BookModel { Title = "Title1", Status = false, Author = "Author1"});
        //        booksContext.Books.Add(new BookModel { Title = "Title2", Status = true, Author = "Author2"});
        //        booksContext.SaveChangesAsync();
        //    }
        //}
        //public ActionResult Index()
        //{
        //    var books = booksContext.Books.ToList();
        //    return View(books);
        //}
        //public ActionResult Add()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public ActionResult Add(BookModel book)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        booksContext.Books.Add(book);
        //        booksContext.SaveChanges();
        //        return RedirectToAction("Index");
        //    }
        //    return View(book);
        //}
        //public ActionResult Change(int id)
        //{
        //    var book = booksContext.Books.Find(id);
        //    return View(book);
        //}

        //[HttpPost]
        //public ActionResult Change(int id, string title, string author)
        //{
        //    var book = booksContext.Books.Find(id);
        //    if (book != null)
        //    {
        //        book.Title = title;
        //        book.Author = author;
        //        booksContext.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}

        //[HttpPost]
        //public ActionResult Delete(int id)
        //{
        //    var book = booksContext.Books.Find(id);
        //    if (book != null)
        //    {
        //        booksContext.Books.Remove(book);
        //        booksContext.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}

        //public ActionResult GiveBook(int id)
        //{
        //    var book = booksContext.Books.Find(id);
        //    ViewBag.Users = new SelectList(userContext.Users.ToList(), "Id", "Name");
        //    return View(book);
        //}

        //[HttpPost]
        //public ActionResult GiveBook(int id, int idUser, bool status, string title)
        //{
        //    var book = booksContext.Books.Find(id);
        //    var user = userContext.Users.Find(idUser);

        //    if (book != null && user != null)
        //    {
        //        book.Status = status;
        //        user.Book = title;

        //        booksContext.SaveChanges();
        //        userContext.SaveChanges();
        //    }
        //    return RedirectToAction("Index");
        //}
    }
}