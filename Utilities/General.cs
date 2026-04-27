using System;
using System.Collections.Generic;
using System.Linq;

namespace CourseHub.Utilities
{
    public static class General
    {
        public static bool GetEnumsFromUrl<T>(string urlInput, T defaultValue, out List<T> enums) where T : struct, Enum
        {
            enums = null;
            if (string.IsNullOrWhiteSpace(urlInput)) return false;

            HashSet<T> enumsSet = new HashSet<T>();
            
            foreach (string enumString in urlInput.Split(','))
            {
                if (!Enum.TryParse(enumString.Trim(), true, out T enumType) || enumType.Equals(defaultValue)) continue;
                enumsSet.Add(enumType);
            }

            enums = enumsSet.ToList();
            return enums.Count > 0;
        }
    }
}
