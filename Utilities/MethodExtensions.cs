using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Web.Mvc;

namespace CourseHub.Utilities
{
    public static class MethodExtensions
    {
        public static string GetDisplayName(this Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DisplayAttribute attribute = field.GetCustomAttribute<DisplayAttribute>();

            return attribute?.Name ?? value.ToString();
        }

        public static string LowerAction(this UrlHelper url, string action, string controller, object routeValues = null)
        {
            return url.Action(action, controller, routeValues).ToLowerInvariant();
        }

        public static RedirectResult RedirectToLowerAction(this Controller c, string action, object routeValues = null)
        {
            string controllerName = c.ControllerContext.RouteData.Values["controller"]?.ToString();
            return RedirectToLowerAction(c, action, null, routeValues);
        }

        public static RedirectResult RedirectToLowerAction(this Controller c, string action, string controller, object routeValues = null)
        {
            UrlHelper url = new UrlHelper(c.Request.RequestContext);
            string urlString = url.LowerAction(action, controller, routeValues);
            return new RedirectResult(urlString);
        }

        public static RedirectResult RedirectToLowerRoute(this Controller c, string routeName, object routeValues = null)
        {
            UrlHelper url = new UrlHelper(c.Request.RequestContext);
            string urlString = url.RouteUrl(routeName, routeValues)?.ToLowerInvariant();
            return new RedirectResult(urlString);
        }
    }
}
