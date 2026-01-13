using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;
using System.Web.Mvc;
using WebApplication5.Models;
using WebApplication5.Services;

namespace WebApplication5.Controllers
{
    public class ReaderController : Controller
    {
        private readonly IReaderService _readerService;

        public ReaderController(IReaderService readerService)
        {
            _readerService = readerService;
        }

        public ActionResult Index()
        {
            return View(_readerService.GetAll());
        }

        public ActionResult Create()
        {
            var reader = new UserModel { RegistrationDate = DateTime.Today };
            return View(reader);
        }

        [HttpPost]
        public ActionResult Create(UserModel reader)
        {
            if (ModelState.IsValid)
            {
                _readerService.Add(reader);
                return RedirectToAction("Index");
            }
            return View(reader);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var reader = _readerService.GetById(id);
                if (reader == null)
                {
                    return HttpNotFound();
                }

                _readerService.Delete(id);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [Route("readers/active")]
        public ActionResult Active()
        {
            var activeReaders = _readerService.GetActiveReaders();
            return View(activeReaders);
        }

        [Route("readers/history/{id}")]
        public ActionResult History(int id)
        {
            var reader = _readerService.GetById(id);
            if (reader == null)
            {
                return HttpNotFound();
            }

            var history = _readerService.GetReaderHistory(id);
            ViewBag.ReaderName = reader.FullName;
            return View(history);
        }
    }

}