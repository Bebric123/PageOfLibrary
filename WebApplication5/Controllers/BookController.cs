using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication5.Models;
using WebApplication5.Services;

namespace WebApplication5.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public ActionResult Index()
        {
            return View(_bookService.GetAll());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(BookModel book)
        {
            if (ModelState.IsValid)
            {
                _bookService.Add(book);
                return RedirectToAction("Index");
            }
            return View(book);
        }

        public ActionResult Edit(int id)
        {
            BookModel book = _bookService.GetById(id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return View(book);
        }

        [HttpPost]
        public ActionResult Edit(BookModel book)
        {
            if (ModelState.IsValid)
            {
                _bookService.Update(book);
                return RedirectToAction("Index");
            }
            return View(book);
        }

        public ActionResult Delete(int id)
        {
            BookModel book = _bookService.GetById(id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            _bookService.Delete(id);
            return RedirectToAction("Index");
        }

        [Route("books/top")]
        public ActionResult Top()
        {
            var topBooks = _bookService.GetTopBooks();
            return View(topBooks);
        }

        [Route("books/by-author/{author}")]
        public ActionResult ByAuthor(string author)
        {
            var books = _bookService.GetByAuthor(author);
            ViewBag.AuthorName = author;
            return View(books);
        }

        public JsonResult GetBookJson()
        {
            var books = _bookService.GetAll();
            return Json(books, JsonRequestBehavior.AllowGet);
        }
    }
}