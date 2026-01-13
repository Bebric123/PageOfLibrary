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
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        public ActionResult Index()
        {
            var loans = _loanService.GetAll();
            return View(loans);
        }

        public ActionResult Create()
        {
            ViewBag.BookId = new SelectList(_loanService.GetAvailableBooks(), "Id", "Title");
            ViewBag.ReaderId = new SelectList(_loanService.GetAllReaders(), "Id", "FullName");

            var loan = new LoanModel { IssueDate = DateTime.Today };
            return View(loan);
        }

        [HttpPost]
        public ActionResult Create(LoanModel loan)
        {
            if (ModelState.IsValid)
            {
                _loanService.Create(loan);
                return RedirectToAction("Index");
            }

            ViewBag.BookId = new SelectList(_loanService.GetAvailableBooks(), "Id", "Title", loan.BookId);
            ViewBag.ReaderId = new SelectList(_loanService.GetAllReaders(), "Id", "FullName", loan.ReaderId);
            return View(loan);
        }

        public ActionResult Return(int id)
        {
            _loanService.ReturnLoan(id);
            return RedirectToAction("Index");
        }

        [Route("loans/active")]
        public ActionResult Active()
        {
            var activeLoans = _loanService.GetActiveLoans();
            return View(activeLoans);
        }
    }
}