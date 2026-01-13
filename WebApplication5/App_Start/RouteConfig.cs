using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication5
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "BooksByAuthor",
                url: "books/by-author/{author}",
                defaults: new { controller = "Book", action = "ByAuthor" }
            );

            routes.MapRoute(
                name: "ReaderHistory",
                url: "readers/history/{id}",
                defaults: new { controller = "Reader", action = "History", id = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "ActiveLoans",
                url: "loans/active",
                defaults: new { controller = "Loan", action = "Active" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Book", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
