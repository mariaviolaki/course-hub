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
    }
}
