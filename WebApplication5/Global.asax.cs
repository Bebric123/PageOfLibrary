using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using WebApplication5.Models;
using WebApplication5.Services;
using MSDI = Microsoft.Extensions.DependencyInjection;

namespace WebApplication5
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ConfigureDependencyInjection();
        }

        private void ConfigureDependencyInjection()
        {
            var services = new MSDI.ServiceCollection();

            services.AddScoped<LibraryContext>();

            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IReaderService, ReaderService>();
            services.AddScoped<ILoanService, LoanService>();

            RegisterControllers(services);

            var serviceProvider = services.BuildServiceProvider();

            DependencyResolver.SetResolver(new MyDependencyResolver(serviceProvider));
        }

        private void RegisterControllers(MSDI.ServiceCollection services)
        {
            var controllerTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(IController).IsAssignableFrom(t) ||
                           (t.Name.EndsWith("Controller") && !t.IsAbstract && !t.IsInterface));

            foreach (var type in controllerTypes)
            {
                services.AddTransient(type);
            }
        }
    }

    public class MyDependencyResolver : IDependencyResolver
    {
        private readonly IServiceProvider _serviceProvider;

        public MyDependencyResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object GetService(Type serviceType)
        {
            return _serviceProvider.GetService(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _serviceProvider.GetServices(serviceType);
        }
    }
}