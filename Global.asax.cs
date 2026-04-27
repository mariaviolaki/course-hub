using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using CourseHub.Data;

namespace CourseHub
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            using (CourseHubContext db = new CourseHubContext())
            {
                DbSeeder.Seed(db);
            }

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        //protected void Application_BeginRequest()
        //{
        //    HttpContext context = HttpContext.Current;
        //    string path = context.Request.Path;

        //    if (path.Any(c => char.IsUpper(c)))
        //        context.Response.RedirectPermanent(path.ToLower() + context.Request.Url.Query);
        //}
    }
}
