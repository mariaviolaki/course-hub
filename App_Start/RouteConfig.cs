using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace CourseHub
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "CourseDetails",
                url: "Courses/{id}",
                defaults: new { controller = "Courses", action = "Course" },
                constraints: new { id = @"\d+" }
            );

            //routes.MapRoute(
            //    name: "DefaultWithId",
            //    url: "{controller}/{action}/{id}"
            //);

            //routes.MapRoute(
            //    name: "CourseActions",
            //    url: "courses/{action}/{id}",
            //    defaults: new { controller = "Courses", id = UrlParameter.Optional }
            //);

            routes.MapRoute(
                name: "HomeMain",
                url: "",
                defaults: new { controller = "Home", action = "Main" }
            );

            routes.MapRoute(
                name: "CoursesMain",
                url: "Courses",
                defaults: new { controller = "Courses", action = "Main" }
            );

            routes.MapRoute(
                name: "ProfileMain",
                url: "Profile",
                defaults: new { controller = "Profile", action = "Main" }
            );

            routes.MapRoute(
                name: "ProfileActions",
                url: "Profile/{action}",
                defaults: new { controller = "Profile" }
            );

            routes.MapRoute(
                name: "Login",
                url: "Login",
                defaults: new { controller = "Home", action = "Login" }
            );

            routes.MapRoute(
                name: "Signup",
                url: "Signup",
                defaults: new { controller = "Home", action = "Signup" }
            );

            

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Main", id = UrlParameter.Optional }
            );
        }
    }
}
