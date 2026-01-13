using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace WebApplication5.Models
{
    public class LibraryContext:DbContext
    {
        public LibraryContext() : base("name=LibraryConnection")
        {
            Database.SetInitializer(new LibraryInitializer());
        }

        public DbSet<BookModel> Books { get; set; }
        public DbSet<UserModel> Readers { get; set; }
        public DbSet<LoanModel> Loans { get; set; }

    }
    public class LibraryInitializer : DropCreateDatabaseIfModelChanges<LibraryContext>
    {
        protected override void Seed(LibraryContext context)
        {
            var books = new List<BookModel>
            {
                new BookModel { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Quantity = 5 },
                new BookModel { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866, Quantity = 3 },
                new BookModel { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Quantity = 4 }
            };
            context.Books.AddRange(books);

            context.SaveChanges();

            base.Seed(context);
        }
    }
}